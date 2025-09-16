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
    public class PlayerStatsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public PlayerStatsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/PlayerStats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerStatsDto>>> GetPlayerStats()
        {
            var stats = await _context.PlayerStats
                .Include(ps => ps.User)          // Join to get Username
                .Include(ps => ps.Team)          // Join to get TeamName
                .Include(ps => ps.Season)        // Join to get SeasonName
                .Include(ps => ps.Competition)  // Join to get CompetitionName
                .Select(ps => new PlayerStatsDto
                {
                    UserId = ps.UserId,
                    Username = ps.User.Username,
                    Appearances = ps.Appearances,
                    Starts = ps.Starts,
                    Goals = ps.Goals,
                    Assists = ps.Assists,
                    YellowCards = ps.YellowCards,
                    RedCards = ps.RedCards,
                    CleanSheets = ps.CleanSheets,
                    TeamName = ps.Team.Name,
                    SeasonName = ps.Season.Name,
                    CompetitionName = ps.Competition != null ? ps.Competition.Name : null
                })
                .ToListAsync();

            return Ok(stats);
        }

        // GET: api/PlayerStats/5
        [HttpGet("{userId}")]
        public async Task<ActionResult<PlayerStatsDto>> GetPlayerStat(int userId)
        {
            var stat = await _context.PlayerStats
                .Include(ps => ps.User)
                .Include(ps => ps.Team)
                .Include(ps => ps.Season)
                .Include(ps => ps.Competition)
                .Where(ps => ps.UserId == userId)
                .Select(ps => new PlayerStatsDto
                {
                    UserId = ps.UserId,
                    Username = ps.User.Username,
                    Appearances = ps.Appearances,
                    Starts = ps.Starts,
                    Goals = ps.Goals,
                    Assists = ps.Assists,
                    YellowCards = ps.YellowCards,
                    RedCards = ps.RedCards,
                    CleanSheets = ps.CleanSheets,
                    TeamName = ps.Team.Name,
                    SeasonName = ps.Season.Name,
                    CompetitionName = ps.Competition != null ? ps.Competition.Name : null
                })
                .FirstOrDefaultAsync();

            if (stat == null)
                return NotFound();

            return Ok(stat);
        }

        // PUT: api/PlayerStats/5
        [HttpPut("{userId}")]
        public async Task<IActionResult> PutPlayerStat(int userId, PlayerStatsDto statDto)
        {
            if (userId != statDto.UserId)
                return BadRequest();

            var stat = await _context.PlayerStats.FindAsync(userId);
            if (stat == null)
                return NotFound();

            // Map DTO to entity
            stat.Appearances = statDto.Appearances;
            stat.Starts = statDto.Starts;
            stat.Goals = statDto.Goals;
            stat.Assists = statDto.Assists;
            stat.YellowCards = statDto.YellowCards;
            stat.RedCards = statDto.RedCards;
            stat.CleanSheets = statDto.CleanSheets;
            // Optionally update TeamId, SeasonId, CompetitionId if needed

            _context.Entry(stat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerStatExists(userId))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/PlayerStats
        [HttpPost]
        public async Task<ActionResult<PlayerStatsDto>> PostPlayerStat(PlayerStatsDto statDto)
        {
            var stat = new PlayerStat
            {
                UserId = statDto.UserId,
                Appearances = statDto.Appearances,
                Starts = statDto.Starts,
                Goals = statDto.Goals,
                Assists = statDto.Assists,
                YellowCards = statDto.YellowCards,
                RedCards = statDto.RedCards,
                CleanSheets = statDto.CleanSheets,
                // Optionally set TeamId, SeasonId, CompetitionId
            };

            _context.PlayerStats.Add(stat);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlayerStat), new { userId = stat.UserId }, statDto);
        }

        // DELETE: api/PlayerStats/5
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeletePlayerStat(int userId)
        {
            var stat = await _context.PlayerStats.FindAsync(userId);
            if (stat == null)
                return NotFound();

            _context.PlayerStats.Remove(stat);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PlayerStatExists(int userId)
        {
            return _context.PlayerStats.Any(e => e.UserId == userId);
        }
    }
}
