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
    public class MatchEventsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public MatchEventsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/MatchEvents
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MatchEventDto>>> GetMatchEvents()
        {
            var events = await _context.MatchEvents
                .Select(me => new MatchEventDto
                {
                    MatchId = me.MatchId,
                    PlayerId = me.PlayerId,
                    RelatedPlayerId = me.RelatedPlayerId,
                    EventTypeId = me.TypeId,
                    TeamId = me.TeamId
                })
                .ToListAsync();

            return Ok(events);
        }

        // GET: api/MatchEvents/5
        [HttpGet("{matchId}")]
        public async Task<ActionResult<IEnumerable<MatchEventWithNamesDto>>> GetMatchEvent(int matchId)
        {
            var events = await _context.MatchEvents
                .Where(me => me.MatchId == matchId)
                .Select(me => new MatchEventWithNamesDto
                {
                    MatchId = me.MatchId,
                    PlayerId = me.PlayerId,
                    PlayerUsername = me.Player.Username, // navigation property
                    RelatedPlayerId = me.RelatedPlayerId,
                    RelatedPlayerUsername = me.RelatedPlayerId != null ? me.RelatedPlayer.Username : null,
                    EventTypeId = me.TypeId,
                    EventTypeName = me.Type.Name, // navigation property
                    TeamId = me.TeamId
                })
                .ToListAsync();

            if (events == null || events.Count == 0)
                return NotFound();

            return Ok(events);
        }

        // POST: api/MatchEvents
        [HttpPost]
        public async Task<ActionResult<MatchEventDto>> PostMatchEvent(MatchEventDto dto)
        {
            var matchEvent = new MatchEvent
            {
                MatchId = dto.MatchId,
                PlayerId = dto.PlayerId,
                RelatedPlayerId = dto.RelatedPlayerId,
                TypeId = dto.EventTypeId,
                TeamId = dto.TeamId
            };

            _context.MatchEvents.Add(matchEvent);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMatchEvent), new { matchId = matchEvent.MatchId }, dto);
        }

        // PUT: api/MatchEvents/5
        [HttpPut("{matchId}/{playerId}")]
        public async Task<IActionResult> PutMatchEvent(int matchId, int playerId, MatchEventDto dto)
        {
            if (matchId != dto.MatchId || playerId != dto.PlayerId)
                return BadRequest();

            var matchEvent = await _context.MatchEvents
                .Where(me => me.MatchId == matchId && me.PlayerId == playerId)
                .FirstOrDefaultAsync();

            if (matchEvent == null)
                return NotFound();

            // Map DTO to entity
            matchEvent.RelatedPlayerId = dto.RelatedPlayerId;
            matchEvent.TypeId = dto.EventTypeId;
            matchEvent.TeamId = dto.TeamId;

            _context.Entry(matchEvent).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatchEventExists(matchId, playerId))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/MatchEvents/5/10
        [HttpDelete("{matchId}/{playerId}")]
        public async Task<IActionResult> DeleteMatchEvent(int matchId, int playerId)
        {
            var matchEvent = await _context.MatchEvents
                .Where(me => me.MatchId == matchId && me.PlayerId == playerId)
                .FirstOrDefaultAsync();

            if (matchEvent == null)
                return NotFound();

            _context.MatchEvents.Remove(matchEvent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MatchEventExists(int matchId, int playerId)
        {
            return _context.MatchEvents.Any(me => me.MatchId == matchId && me.PlayerId == playerId);
        }
    }
}
