using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamStatsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public TeamStatsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/TeamStats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamStatsDto>>> GetTeamStats()
        {
            var stats = await _context.TeamStats
                .Include(ts => ts.Team)   // Include Team navigation property
                .Include(ts => ts.Season) // Include Season navigation property
                .Select(ts => new TeamStatsDto
                {
                    TeamId = ts.TeamId,
                    TeamName = ts.Team != null ? ts.Team.Name : null, // Match your property name
                    SeasonName = ts.Season != null ? ts.Season.Name : null,

                    Played = ts.Played,
                    Wins = ts.Wins,
                    Draws = ts.Draws,
                    Losses = ts.Losses,
                    GoalsFor = ts.GoalsFor,
                    GoalsAgainst = ts.GoalsAgainst,
                    CleanSheets = ts.CleanSheets,
                })
                .ToListAsync();

            return Ok(stats);
        }

        // GET: api/TeamStats/5
        [HttpGet("{teamId}")]
        public async Task<ActionResult<TeamStatsDto>> GetTeamStat(int teamId)
        {
            var stat = await _context.TeamStats
                .Include(ts => ts.Team)
                .Include(ts => ts.Season)
                .Where(ts => ts.TeamId == teamId)
                .Select(ts => new TeamStatsDto
                {
                    TeamId = ts.TeamId,
                    TeamName = ts.Team != null ? ts.Team.Name : null,
                    SeasonName = ts.Season != null ? ts.Season.Name : null,

                    Played = ts.Played,
                    Wins = ts.Wins,
                    Draws = ts.Draws,
                    Losses = ts.Losses,
                    GoalsFor = ts.GoalsFor,
                    GoalsAgainst = ts.GoalsAgainst,
                    CleanSheets = ts.CleanSheets,
                })
                .FirstOrDefaultAsync();

            if (stat == null)
                return NotFound();

            return Ok(stat);
        }

        // PUT: api/TeamStats/5
        [HttpPut("{teamId}")]
        public async Task<IActionResult> PutTeamStat(int teamId, TeamStatsDto dto)
        {
            if (teamId != dto.TeamId)
                return BadRequest();

            var stat = await _context.TeamStats.FindAsync(teamId);
            if (stat == null)
                return NotFound();

            // Map DTO to entity
            stat.Played = dto.Played;
            stat.Wins = dto.Wins;
            stat.Draws = dto.Draws;
            stat.Losses = dto.Losses;
            stat.GoalsFor = dto.GoalsFor;
            stat.GoalsAgainst = dto.GoalsAgainst;
            stat.CleanSheets = dto.CleanSheets;

            _context.Entry(stat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TeamStatExists(teamId))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/TeamStats
        [HttpPost]
        public async Task<ActionResult<TeamStatsDto>> PostTeamStat(TeamStatsDto dto)
        {
            var stat = new TeamStat
            {
                TeamId = dto.TeamId,
                Played = dto.Played,
                Wins = dto.Wins,
                Draws = dto.Draws,
                Losses = dto.Losses,
                GoalsFor = dto.GoalsFor,
                GoalsAgainst = dto.GoalsAgainst,
                CleanSheets = dto.CleanSheets,
            };

            _context.TeamStats.Add(stat);
            await _context.SaveChangesAsync();

            // Return DTO
            dto.TeamName = stat.Team != null ? stat.Team.Name : null;
            dto.SeasonName = stat.Season != null ? stat.Season.Name : null;

            return CreatedAtAction(nameof(GetTeamStat), new { teamId = stat.TeamId }, dto);
        }

        // DELETE: api/TeamStats/5
        [HttpDelete("{teamId}")]
        public async Task<IActionResult> DeleteTeamStat(int teamId)
        {
            var stat = await _context.TeamStats.FindAsync(teamId);
            if (stat == null)
                return NotFound();

            _context.TeamStats.Remove(stat);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TeamStatExists(int teamId)
        {
            return _context.TeamStats.Any(e => e.TeamId == teamId);
        }
    }
}
