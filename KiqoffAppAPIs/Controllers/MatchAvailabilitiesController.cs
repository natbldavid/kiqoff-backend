using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchAvailabilityController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public MatchAvailabilityController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/MatchAvailability
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MatchAvailabilityDto>>> GetMatchAvailability()
        {
            var availability = await _context.MatchAvailabilities
                .GroupBy(ma => ma.MatchId)
                .Select(g => new MatchAvailabilityDto
                {
                    MatchId = g.Key,
                    Players = g.Select(ma => new PlayerSelectionDto
                    {
                        UserId = ma.UserId,
                        RsvpStatus = ma.RsvpStatus,
                        SelectionStatus = ma.SelectionStatus
                    }).ToList()
                })
                .ToListAsync();

            return Ok(availability);
        }

        // GET: api/MatchAvailability/5
        [HttpGet("{matchId}")]
        public async Task<ActionResult<MatchAvailabilityDto>> GetMatchAvailability(int matchId)
        {
            var players = await _context.MatchAvailabilities
                .Where(ma => ma.MatchId == matchId)
                .Select(ma => new PlayerSelectionDto
                {
                    UserId = ma.UserId,
                    RsvpStatus = ma.RsvpStatus,
                    SelectionStatus = ma.SelectionStatus
                })
                .ToListAsync();

            if (!players.Any())
                return NotFound();

            var result = new MatchAvailabilityDto
            {
                MatchId = matchId,
                Players = players
            };

            return Ok(result);
        }

        // PUT: api/MatchAvailability/5
        [HttpPut("{matchId}")]
        public async Task<IActionResult> PutMatchAvailability(int matchId, MatchAvailabilityDto matchDto)
        {
            var existingRecords = await _context.MatchAvailabilities
                .Where(ma => ma.MatchId == matchId)
                .ToListAsync();

            if (!existingRecords.Any())
                return NotFound();

            // Update existing records or add new ones
            foreach (var playerDto in matchDto.Players)
            {
                var record = existingRecords.FirstOrDefault(r => r.UserId == playerDto.UserId);
                if (record != null)
                {
                    record.RsvpStatus = playerDto.RsvpStatus;
                    record.SelectionStatus = playerDto.SelectionStatus;
                }
                else
                {
                    _context.MatchAvailabilities.Add(new MatchAvailability
                    {
                        MatchId = matchId,
                        UserId = playerDto.UserId,
                        RsvpStatus = playerDto.RsvpStatus,
                        SelectionStatus = playerDto.SelectionStatus
                    });
                }
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/MatchAvailability
        [HttpPost]
        public async Task<ActionResult<MatchAvailabilityDto>> PostMatchAvailability(MatchAvailabilityDto matchDto)
        {
            foreach (var player in matchDto.Players)
            {
                _context.MatchAvailabilities.Add(new MatchAvailability
                {
                    MatchId = matchDto.MatchId,
                    UserId = player.UserId,
                    RsvpStatus = player.RsvpStatus,
                    SelectionStatus = player.SelectionStatus
                });
            }

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMatchAvailability), new { matchId = matchDto.MatchId }, matchDto);
        }

        // DELETE: api/MatchAvailability/5
        [HttpDelete("{matchId}")]
        public async Task<IActionResult> DeleteMatchAvailability(int matchId)
        {
            var records = await _context.MatchAvailabilities
                .Where(ma => ma.MatchId == matchId)
                .ToListAsync();

            if (!records.Any())
                return NotFound();

            _context.MatchAvailabilities.RemoveRange(records);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MatchAvailabilityExists(int matchId)
        {
            return _context.MatchAvailabilities.Any(ma => ma.MatchId == matchId);
        }
    }
}
