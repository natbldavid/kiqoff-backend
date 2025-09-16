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
    public class MatchAppearancesController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public MatchAppearancesController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/MatchAppearances
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MatchAppearanceDto>>> GetMatchAppearances()
        {
            var appearances = await _context.MatchAppearances
                .Include(ma => ma.Match)
                .Include(ma => ma.User)
                .Include(ma => ma.Position)
                .Select(ma => new MatchAppearanceDto
                {
                    MatchId = ma.MatchId,
                    OpponentName = ma.Match.OpponentName,
                    KickoffAt = ma.Match.KickoffAt,

                    PlayerId = ma.UserId,
                    Username = ma.User.Username,
                    FirstName = ma.User.FirstName,
                    LastName = ma.User.LastName,
                    AvatarUrl = ma.User.DisplayPhotoUrl, // or AvatarUrl if that’s your DB column

                    Started = ma.Started,
                    PositionId = ma.PositionId,
                    PositionName = ma.Position != null ? ma.Position.Name : null,
                    PositionCode = ma.Position != null ? ma.Position.Code : null
                })
                .ToListAsync();

            return Ok(appearances);
        }

        // GET: api/MatchAppearances/5
        [HttpGet("{matchId}")]
        public async Task<ActionResult<IEnumerable<MatchAppearanceDto>>> GetAppearancesForMatch(int matchId)
        {
            var appearances = await _context.MatchAppearances
                .Where(ma => ma.MatchId == matchId)
                .Include(ma => ma.Match)
                .Include(ma => ma.User)
                .Include(ma => ma.Position)
                .Select(ma => new MatchAppearanceDto
                {
                    MatchId = ma.MatchId,
                    OpponentName = ma.Match.OpponentName,
                    KickoffAt = ma.Match.KickoffAt,

                    PlayerId = ma.UserId,
                    Username = ma.User.Username,
                    FirstName = ma.User.FirstName,
                    LastName = ma.User.LastName,
                    AvatarUrl = ma.User.DisplayPhotoUrl,

                    Started = ma.Started,
                    PositionId = ma.PositionId,
                    PositionName = ma.Position != null ? ma.Position.Name : null,
                    PositionCode = ma.Position != null ? ma.Position.Code : null
                })
                .ToListAsync();

            if (!appearances.Any())
                return NotFound();

            return Ok(appearances);
        }

        // POST: api/MatchAppearances
        [HttpPost]
        public async Task<ActionResult<MatchAppearanceDto>> PostMatchAppearance(MatchAppearanceDto dto)
        {
            var matchAppearance = new MatchAppearance
            {
                MatchId = dto.MatchId,
                UserId = dto.PlayerId,
                Started = dto.Started,
                PositionId = dto.PositionId
            };

            _context.MatchAppearances.Add(matchAppearance);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAppearancesForMatch), new { matchId = matchAppearance.MatchId }, dto);
        }

        // PUT: api/MatchAppearances/5
        [HttpPut("{matchId}/{playerId}")]
        public async Task<IActionResult> PutMatchAppearance(int matchId, int playerId, MatchAppearanceDto dto)
        {
            var ma = await _context.MatchAppearances
                .FirstOrDefaultAsync(m => m.MatchId == matchId && m.UserId == playerId);

            if (ma == null)
                return NotFound();

            ma.Started = dto.Started;
            ma.PositionId = dto.PositionId;

            _context.Entry(ma).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/MatchAppearances/5/10
        [HttpDelete("{matchId}/{playerId}")]
        public async Task<IActionResult> DeleteMatchAppearance(int matchId, int playerId)
        {
            var ma = await _context.MatchAppearances
                .FirstOrDefaultAsync(m => m.MatchId == matchId && m.UserId == playerId);

            if (ma == null)
                return NotFound();

            _context.MatchAppearances.Remove(ma);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
