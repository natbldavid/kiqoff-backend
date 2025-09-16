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
    public class GamesController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public GamesController(KiqOffDbContext context)
        {
            _context = context;
        }

        // POST: api/Games
        [HttpPost]
        public async Task<ActionResult<GameDto>> CreateGame(GameCreateDto dto)
        {
            var match = new Match
            {
                TeamId = dto.TeamId,
                OpponentName = dto.OpponentName,
                SeasonId = dto.SeasonId,
                CompetitionId = dto.CompetitionId,
                VenueId = dto.VenueId,
                KickoffAt = dto.KickoffAt,
                MeetAt = dto.MeetAt,
                Status = dto.Status
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            // Pre-populate match_availability if any players are invited
            if (dto.InvitedPlayerIds != null && dto.InvitedPlayerIds.Any())
            {
                var availabilities = dto.InvitedPlayerIds.Select(playerId => new MatchAvailability
                {
                    MatchId = match.Id,
                    UserId = playerId,
                    RsvpStatus = "Pending",
                    SelectionStatus = "NotSelected"
                }).ToList();

                _context.MatchAvailabilities.AddRange(availabilities);
                await _context.SaveChangesAsync();
            }

            var gameDto = await GetGameDto(match.Id);
            return CreatedAtAction(nameof(GetGameById), new { id = match.Id }, gameDto);
        }

        // GET: api/Games/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GameDto>> GetGameById(int id)
        {
            var gameDto = await GetGameDto(id);
            if (gameDto == null) return NotFound();
            return Ok(gameDto);
        }

        // PUT: api/Games/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGame(int id, GameUpdateDto dto)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            // Update basic fields
            match.OpponentName = dto.OpponentName ?? match.OpponentName;
            match.VenueId = dto.VenueId ?? match.VenueId;
            match.KickoffAt = dto.KickoffAt ?? match.KickoffAt;
            match.MeetAt = dto.MeetAt ?? match.MeetAt;
            match.Status = dto.Status ?? match.Status;

            _context.Entry(match).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            // Update invited/available players
            if (dto.UpdatedPlayerIds != null)
            {
                var toRemove = _context.MatchAvailabilities
                    .Where(ma => ma.MatchId == match.Id && !dto.UpdatedPlayerIds.Contains(ma.UserId))
                    .ToList();
                _context.MatchAvailabilities.RemoveRange(toRemove);

                var existingPlayerIds = _context.MatchAvailabilities
                    .Where(ma => ma.MatchId == match.Id)
                    .Select(ma => ma.UserId)
                    .ToList();

                var toAdd = dto.UpdatedPlayerIds
                    .Where(pid => !existingPlayerIds.Contains(pid))
                    .Select(pid => new MatchAvailability
                    {
                        MatchId = match.Id,
                        UserId = pid,
                        RsvpStatus = "Pending",
                        SelectionStatus = "NotSelected"
                    }).ToList();

                if (toAdd.Any()) _context.MatchAvailabilities.AddRange(toAdd);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE: api/Games/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null) return NotFound();

            // Remove associated match availability
            var availabilities = _context.MatchAvailabilities.Where(ma => ma.MatchId == id);
            _context.MatchAvailabilities.RemoveRange(availabilities);

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Helper to return GameDto
        private async Task<GameDto> GetGameDto(int matchId)
        {
            return await _context.Matches
                .Include(m => m.Team)
                .Include(m => m.Season)
                .Include(m => m.Competition)
                .Include(m => m.Venue)
                .Where(m => m.Id == matchId)
                .Select(m => new GameDto
                {
                    Id = m.Id,
                    OpponentName = m.OpponentName,
                    KickoffAt = m.KickoffAt,
                    MeetAt = m.MeetAt,
                    Status = m.Status,
                    TeamId = m.TeamId,
                    TeamName = m.Team != null ? m.Team.Name : null,
                    SeasonId = m.SeasonId,
                    SeasonName = m.Season != null ? m.Season.Name : null,
                    CompetitionId = m.CompetitionId,
                    CompetitionName = m.Competition != null ? m.Competition.Name : null,
                    VenueId = m.VenueId,
                    VenueName = m.Venue != null ? m.Venue.Name : null
                })
                .FirstOrDefaultAsync();
        }
    }
}
