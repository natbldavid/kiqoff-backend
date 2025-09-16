// Controllers/MatchResultsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchResultsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;
        private readonly ILogger<MatchResultsController> _logger;

        public MatchResultsController(KiqOffDbContext context, ILogger<MatchResultsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private static string ComputeResult(int homeGoals, int awayGoals)
            => homeGoals > awayGoals ? "win"
             : homeGoals < awayGoals ? "loss"
             : "draw";

        // PUT: api/MatchResults
        [HttpPut]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        [ProducesResponseType(typeof(ProblemDetails), 500)]
        public async Task<IActionResult> UpdateMatchResult([FromBody] MatchResultUpdateDto dto)
        {
            if (dto == null)
                return BadRequest(ProblemDetailsFactory.CreateProblemDetails(HttpContext, 400, "Body is required"));
            if (dto.MatchId <= 0)
                return BadRequest(ProblemDetailsFactory.CreateProblemDetails(HttpContext, 400, "MatchId must be a positive integer"));

            _logger.LogInformation(
                "UpdateMatchResult: MatchId={MatchId}, HomeGoals={HomeGoals}, AwayGoals={AwayGoals}, Appearances={AppCount}, Events={EvtCount}",
                dto.MatchId, dto.HomeGoals, dto.AwayGoals, dto.Appearances?.Count ?? 0, dto.TeamEvents?.Count ?? 0
            );

            // We need match details to know TeamId/SeasonId/CompetitionId.
            var match = await _context.Matches
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == dto.MatchId);

            if (match == null)
                return BadRequest(ProblemDetailsFactory.CreateProblemDetails(HttpContext, 400, $"Match {dto.MatchId} not found"));

            var teamId = match.TeamId;
            var seasonId = match.SeasonId;
            var competitionId = match.CompetitionId; // can be null

            await using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                // -------- Upsert MatchResultCache (also carries the non-null Result string) --------
                var resultCache = await _context.MatchResultCaches
                    .FirstOrDefaultAsync(m => m.MatchId == dto.MatchId);

                var isNewResultCache = resultCache == null;
                var computedResult = ComputeResult(dto.HomeGoals, dto.AwayGoals);

                if (resultCache == null)
                {
                    resultCache = new MatchResultCache
                    {
                        MatchId = dto.MatchId,
                        HomeGoals = dto.HomeGoals,
                        AwayGoals = dto.AwayGoals,
                        Result = computedResult, // NOT NULL column
                        UpdatedAt = System.DateTime.UtcNow
                    };
                    _context.MatchResultCaches.Add(resultCache);
                }
                else
                {
                    resultCache.HomeGoals = dto.HomeGoals;
                    resultCache.AwayGoals = dto.AwayGoals;
                    resultCache.Result = computedResult; // keep in sync
                    resultCache.UpdatedAt = System.DateTime.UtcNow;
                    _context.MatchResultCaches.Update(resultCache);
                }

                // -------- Replace MatchAppearances for this match --------
                if (dto.Appearances != null)
                {
                    var existingAppearances = await _context.MatchAppearances
                        .Where(ma => ma.MatchId == dto.MatchId)
                        .ToListAsync();

                    _context.MatchAppearances.RemoveRange(existingAppearances);

                    var newAppearances = dto.Appearances.Select(a => new MatchAppearance
                    {
                        MatchId = dto.MatchId,
                        UserId = a.PlayerId,               // your DTO uses PlayerId as the user identifier
                        Started = a.Started,
                        PositionId = a.PositionId > 0 ? a.PositionId : 0 // entity is non-nullable int
                    }).ToList();

                    _context.MatchAppearances.AddRange(newAppearances);
                }

                // -------- Replace MatchEvents for this match (manager's team) --------
                if (dto.TeamEvents != null)
                {
                    var existingEvents = await _context.MatchEvents
                        .Where(e => e.MatchId == dto.MatchId)
                        .ToListAsync();

                    _context.MatchEvents.RemoveRange(existingEvents);

                    var newEvents = dto.TeamEvents.Select(e => new MatchEvent
                    {
                        MatchId = dto.MatchId,
                        PlayerId = e.PlayerId,
                        RelatedPlayerId = e.RelatedPlayerId,
                        TeamId = e.TeamId,
                        // FK to match_event_types.id — property on entity is typically TypeId
                        TypeId = e.EventTypeId
                        // If you add a Minute property to the entity later, map it here.
                    }).ToList();

                    _context.MatchEvents.AddRange(newEvents);
                }

                await _context.SaveChangesAsync();

                // -------- Stats upsert (ONLY when creating a result for the first time) --------
                if (isNewResultCache)
                {
                    // TEAM STATS: upsert for (TeamId, SeasonId)
                    var teamStat = await _context.TeamStats
                        .FirstOrDefaultAsync(ts => ts.TeamId == teamId && ts.SeasonId == seasonId);

                    if (teamStat == null)
                    {
                        teamStat = new TeamStat
                        {
                            TeamId = teamId,
                            SeasonId = seasonId,
                            Played = 0,
                            Wins = 0,
                            Draws = 0,
                            Losses = 0,
                            GoalsFor = 0,
                            GoalsAgainst = 0,
                            CleanSheets = 0,
                            LastCalculatedAt = System.DateTime.UtcNow
                        };
                        _context.TeamStats.Add(teamStat);
                    }

                    teamStat.Played += 1;
                    switch (computedResult)
                    {
                        case "win": teamStat.Wins += 1; break;
                        case "draw": teamStat.Draws += 1; break;
                        case "loss": teamStat.Losses += 1; break;
                    }

                    teamStat.GoalsFor += dto.HomeGoals;      // manager's team == home
                    teamStat.GoalsAgainst += dto.AwayGoals;
                    if (dto.AwayGoals == 0) teamStat.CleanSheets += 1;

                    teamStat.LastCalculatedAt = System.DateTime.UtcNow;

                    // PLAYER STATS: build per-player increments
                    var playedUserIds = (dto.Appearances ?? new List<MatchAppearanceDto>())
                        .Select(a => a.PlayerId)
                        .Distinct()
                        .ToList();

                    var startedUserIds = (dto.Appearances ?? new List<MatchAppearanceDto>())
                        .Where(a => a.Started)
                        .Select(a => a.PlayerId)
                        .Distinct()
                        .ToList();

                    // Collect event type names for used ids (Goal/Assist/Yellow Card/Red Card)
                    var usedTypeIds = (dto.TeamEvents ?? new List<MatchEventDto>())
                        .Select(e => e.EventTypeId)
                        .Distinct()
                        .ToList();

                    var typeNameById = new Dictionary<int, string>();
                    if (usedTypeIds.Count > 0)
                    {
                        var types = await _context.Set<MatchEventType>()
                            .Where(t => usedTypeIds.Contains(t.Id))
                            .ToListAsync();

                        foreach (var t in types)
                            typeNameById[t.Id] = (t.Name ?? "").Trim().ToLowerInvariant();
                    }

                    // Count events per user
                    var goalsByUser = new Dictionary<int, int>();
                    var assistsByUser = new Dictionary<int, int>();
                    var yellowByUser = new Dictionary<int, int>();
                    var redByUser = new Dictionary<int, int>();

                    foreach (var ev in (dto.TeamEvents ?? new List<MatchEventDto>()))
                    {
                        if (!typeNameById.TryGetValue(ev.EventTypeId, out var nm)) continue;
                        var uid = ev.PlayerId;

                        if (nm == "goal")
                            goalsByUser[uid] = (goalsByUser.TryGetValue(uid, out var g) ? g : 0) + 1;
                        else if (nm == "assist")
                            assistsByUser[uid] = (assistsByUser.TryGetValue(uid, out var a) ? a : 0) + 1;
                        else if (nm == "yellow card" || nm == "yellow")
                            yellowByUser[uid] = (yellowByUser.TryGetValue(uid, out var y) ? y : 0) + 1;
                        else if (nm == "red card" || nm == "red")
                            redByUser[uid] = (redByUser.TryGetValue(uid, out var r) ? r : 0) + 1;
                    }

                    // Upsert each player's row for (UserId, TeamId, SeasonId, CompetitionId)
                    foreach (var userId in playedUserIds)
                    {
                        var ps = await _context.PlayerStats.FirstOrDefaultAsync(p =>
                            p.UserId == userId &&
                            p.TeamId == teamId &&
                            p.SeasonId == seasonId &&
                            p.CompetitionId == competitionId
                        );

                        if (ps == null)
                        {
                            ps = new PlayerStat
                            {
                                UserId = userId,
                                TeamId = teamId,
                                SeasonId = seasonId,
                                CompetitionId = competitionId,
                                Appearances = 0,
                                Starts = 0,
                                Goals = 0,
                                Assists = 0,
                                YellowCards = 0,
                                RedCards = 0,
                                CleanSheets = 0,
                                LastCalculatedAt = System.DateTime.UtcNow
                            };
                            _context.PlayerStats.Add(ps);
                        }

                        ps.Appearances += 1;
                        if (startedUserIds.Contains(userId)) ps.Starts += 1;

                        if (goalsByUser.TryGetValue(userId, out var g)) ps.Goals += g;
                        if (assistsByUser.TryGetValue(userId, out var a)) ps.Assists += a;
                        if (yellowByUser.TryGetValue(userId, out var y)) ps.YellowCards += y;
                        if (redByUser.TryGetValue(userId, out var r)) ps.RedCards += r;

                        if (dto.AwayGoals == 0) ps.CleanSheets += 1; // award to all who played

                        ps.LastCalculatedAt = System.DateTime.UtcNow;
                    }
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return NoContent();
            }
            catch (DbUpdateException dbx)
            {
                await tx.RollbackAsync();
                var root = dbx.GetBaseException()?.Message ?? dbx.Message;
                _logger.LogError(dbx, "DbUpdateException saving match result for MatchId={MatchId}: {Error}", dto.MatchId, root);
                return Problem(detail: root, title: "Database update failed", statusCode: 400);
            }
            catch (System.Exception ex)
            {
                await tx.RollbackAsync();
                var root = ex.GetBaseException()?.Message ?? ex.Message;
                _logger.LogError(ex, "Unhandled error saving match result for MatchId={MatchId}: {Error}", dto.MatchId, root);
                return Problem(detail: root, title: "Unhandled server error", statusCode: 500);
            }
        }

        // GET: api/MatchResults/{matchId}
        [HttpGet("{matchId:int}")]
        public async Task<ActionResult<MatchResultCache>> GetMatchResult(int matchId)
        {
            var result = await _context.MatchResultCaches
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MatchId == matchId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
