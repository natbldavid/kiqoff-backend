using Microsoft.AspNetCore.Mvc;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KiqoffAppAPIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public TeamsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/teams?userId=123
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamDTO>>> GetTeams([FromQuery] int? userId)
        {
            var query = _context.Teams.AsQueryable();

            if (userId.HasValue)
            {
                // Optional: only return teams that the user is a member of
                query = query.Where(t => t.TeamMemberships.Any(tm => tm.UserId == userId.Value));
            }

            var teams = await query
                .Select(t => new TeamDTO
                {
                    Id = t.Id,
                    Name = t.Name,
                    BadgeUrl = t.BadgeUrl
                })
                .ToListAsync();

            return Ok(teams);
        }
    }
}
