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
    public class GameViewsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public GameViewsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/GameViews
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GameWithEventsDto>>> GetGames()
        {
            var games = await (
                from match in _context.Matches
                join result in _context.MatchResultCaches
                    on match.Id equals result.MatchId into res
                from result in res.DefaultIfEmpty() // left join
                select new GameWithEventsDto
                {
                    MatchId = match.Id,
                    OpponentName = match.OpponentName,
                    KickoffAt = match.KickoffAt,
                    Status = match.Status,
                    HomeGoals = result != null ? (int?)result.HomeGoals : null,
                    AwayGoals = result != null ? (int?)result.AwayGoals : null,
                    Events = _context.MatchEvents
                        .Where(me => me.MatchId == match.Id)
                        .Select(me => new EventDetailDto
                        {
                            EventType = me.Type != null ? me.Type.Name : null,
                            PlayerName = me.Player != null ? me.Player.Username : null,
                            RelatedPlayerName = me.RelatedPlayer != null ? me.RelatedPlayer.Username : null,
                            TeamName = me.Team != null ? me.Team.Name : null
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(games);
        }

        // GET: api/GameViews/5
        [HttpGet("{matchId}")]
        public async Task<ActionResult<GameWithEventsDto>> GetGame(int matchId)
        {
            var game = await (
                from match in _context.Matches
                join result in _context.MatchResultCaches
                    on match.Id equals result.MatchId into res
                from result in res.DefaultIfEmpty() // left join
                where match.Id == matchId
                select new GameWithEventsDto
                {
                    MatchId = match.Id,
                    OpponentName = match.OpponentName,
                    KickoffAt = match.KickoffAt,
                    Status = match.Status,
                    HomeGoals = result != null ? (int?)result.HomeGoals : null,
                    AwayGoals = result != null ? (int?)result.AwayGoals : null,
                    Events = _context.MatchEvents
                        .Where(me => me.MatchId == match.Id)
                        .Select(me => new EventDetailDto
                        {
                            EventType = me.Type != null ? me.Type.Name : null,
                            PlayerName = me.Player != null ? me.Player.Username : null,
                            RelatedPlayerName = me.RelatedPlayer != null ? me.RelatedPlayer.Username : null,
                            TeamName = me.Team != null ? me.Team.Name : null
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (game == null)
                return NotFound();

            return Ok(game);
        }
    }
}
