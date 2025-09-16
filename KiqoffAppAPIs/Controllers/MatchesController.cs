using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public MatchesController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/Matches
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MatchDto>>> GetMatches()
        {
            var matches = await _context.Matches
                .Select(m => new MatchDto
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
                    VenueName = m.Venue != null ? m.Venue.Name : null,

                    // Creator / audit
                    CreatedBy = m.CreatedBy,
                    CreatedByFullName = m.CreatedByNavigation != null
                        ? (m.CreatedByNavigation.FirstName + " " + m.CreatedByNavigation.LastName)
                        : null,
                    UpdatedBy = m.UpdatedBy,
                    UpdatedByFullName = m.UpdatedByNavigation != null
                        ? (m.UpdatedByNavigation.FirstName + " " + m.UpdatedByNavigation.LastName)
                        : null,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .ToListAsync();

            return Ok(matches);
        }

        // GET: api/Matches/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MatchDto>> GetMatch(int id)
        {
            var match = await _context.Matches
                .Where(m => m.Id == id)
                .Select(m => new MatchDto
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
                    VenueName = m.Venue != null ? m.Venue.Name : null,

                    CreatedBy = m.CreatedBy,
                    CreatedByFullName = m.CreatedByNavigation != null
                        ? (m.CreatedByNavigation.FirstName + " " + m.CreatedByNavigation.LastName)
                        : null,
                    UpdatedBy = m.UpdatedBy,
                    UpdatedByFullName = m.UpdatedByNavigation != null
                        ? (m.UpdatedByNavigation.FirstName + " " + m.UpdatedByNavigation.LastName)
                        : null,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (match == null)
                return NotFound();

            return Ok(match);
        }

        // POST: api/Matches
        [HttpPost]
        public async Task<IActionResult> PostMatch(MatchDto dto)
        {
            // FK sanity — clear 400s instead of 500s
            if (!await _context.Teams.AnyAsync(t => t.Id == dto.TeamId))
                return BadRequest("Invalid TeamId");
            if (!await _context.Seasons.AnyAsync(s => s.Id == dto.SeasonId))
                return BadRequest("Invalid SeasonId");
            if (dto.CompetitionId.HasValue &&
                !await _context.Competitions.AnyAsync(c => c.Id == dto.CompetitionId.Value))
                return BadRequest("Invalid CompetitionId");
            if (dto.VenueId.HasValue &&
                !await _context.Venues.AnyAsync(v => v.Id == dto.VenueId.Value))
                return BadRequest("Invalid VenueId");

            // REQUIRED: CreatedBy must exist
            if (!await _context.Users.AnyAsync(u => u.Id == dto.CreatedBy))
                return BadRequest("Invalid CreatedBy");

            // Optional: prevent duplicates
            var exists = await _context.Matches.AnyAsync(m =>
                m.TeamId == dto.TeamId && m.KickoffAt == dto.KickoffAt);
            if (exists)
                return Conflict("A match for this team at this kickoff already exists.");

            // Normalize status (keep whatever you prefer)
            var status = (dto.Status ?? "scheduled").Trim();
            if (status.Equals("Scheduled", StringComparison.OrdinalIgnoreCase)) status = "scheduled";
            if (status.Equals("Played", StringComparison.OrdinalIgnoreCase)) status = "played";

            var now = DateTime.UtcNow;

            var match = new Match
            {
                OpponentName = dto.OpponentName,
                KickoffAt = dto.KickoffAt,
                MeetAt = dto.MeetAt,
                Status = status,

                TeamId = dto.TeamId,
                SeasonId = dto.SeasonId,
                CompetitionId = dto.CompetitionId,
                VenueId = dto.VenueId,

                CreatedBy = dto.CreatedBy,
                UpdatedBy = dto.CreatedBy,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Matches.Add(match);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // surface provider message (e.g., FK constraint)
                return Problem(ex.InnerException?.Message ?? ex.Message, statusCode: 400);
            }

            // Build response DTO (including name)
            var creatorName = await _context.Users
                .Where(u => u.Id == match.CreatedBy)
                .Select(u => u.FirstName + " " + u.LastName)
                .FirstOrDefaultAsync();

            dto.Id = match.Id;
            dto.Status = match.Status;
            dto.CreatedAt = match.CreatedAt;
            dto.UpdatedAt = match.UpdatedAt;
            dto.CreatedByFullName = creatorName;

            return CreatedAtAction(nameof(GetMatch), new { id = match.Id }, dto);
        }

        // PUT: api/Matches/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMatch(int id, MatchDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var match = await _context.Matches.FindAsync(id);
            if (match == null)
                return NotFound();

            // optional FK sanity if these can change
            if (!await _context.Teams.AnyAsync(t => t.Id == dto.TeamId))
                return BadRequest("Invalid TeamId");
            if (!await _context.Seasons.AnyAsync(s => s.Id == dto.SeasonId))
                return BadRequest("Invalid SeasonId");
            if (dto.CompetitionId.HasValue &&
                !await _context.Competitions.AnyAsync(c => c.Id == dto.CompetitionId.Value))
                return BadRequest("Invalid CompetitionId");
            if (dto.VenueId.HasValue &&
                !await _context.Venues.AnyAsync(v => v.Id == dto.VenueId.Value))
                return BadRequest("Invalid VenueId");

            // Map updates
            match.OpponentName = dto.OpponentName;
            match.KickoffAt = dto.KickoffAt;
            match.MeetAt = dto.MeetAt;

            var status = (dto.Status ?? "scheduled").Trim();
            if (status.Equals("Scheduled", StringComparison.OrdinalIgnoreCase)) status = "scheduled";
            if (status.Equals("Played", StringComparison.OrdinalIgnoreCase)) status = "played";
            match.Status = status;

            match.TeamId = dto.TeamId;
            match.SeasonId = dto.SeasonId;
            match.CompetitionId = dto.CompetitionId;
            match.VenueId = dto.VenueId;

            // UpdatedBy is optional; if provided & valid, set it
            if (dto.UpdatedBy.HasValue && await _context.Users.AnyAsync(u => u.Id == dto.UpdatedBy.Value))
                match.UpdatedBy = dto.UpdatedBy;

            match.UpdatedAt = DateTime.UtcNow;

            _context.Entry(match).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatchExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Matches/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null)
                return NotFound();

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MatchExists(int id)
        {
            return _context.Matches.Any(m => m.Id == id);
        }
    }
}
