using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.DTOs;
using KiqoffAppAPIs.Models;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookupsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;
        public LookupsController(KiqOffDbContext context) { _context = context; }

        // GET: api/Lookups/teams
        [HttpGet("teams")]
        public async Task<ActionResult<IEnumerable<TeamLookupDto>>> Teams()
        {
            var data = await _context.Teams
                .AsNoTracking()
                .Select(t => new TeamLookupDto { Id = t.Id, Name = t.Name, BadgeUrl = t.BadgeUrl })
                .ToListAsync();
            return Ok(data);
        }

        // GET: api/Lookups/positions
        [HttpGet("positions")]
        public async Task<ActionResult<IEnumerable<PositionLookupDto>>> Positions()
        {
            var data = await _context.Positions
                .AsNoTracking()
                .Select(p => new PositionLookupDto { Id = p.Id, Code = p.Code, Name = p.Name })
                .ToListAsync();
            return Ok(data);
        }

        // GET: api/Lookups/roles
        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<RoleLookupDto>>> Roles()
        {
            var data = await _context.Roles
                .AsNoTracking()
                .Select(r => new RoleLookupDto { Id = r.Id, Code = r.Code, Name = r.Name })
                .ToListAsync();
            return Ok(data);
        }

        // GET: api/Lookups/seasons
        [HttpGet("seasons")]
        public async Task<ActionResult<IEnumerable<SeasonLookupDto>>> Seasons()
        {
            var data = await _context.Seasons
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new SeasonLookupDto { Id = s.Id, Name = s.Name })
                .ToListAsync();

            return Ok(data);
        }

        // GET: api/Lookups/competitions
        [HttpGet("competitions")]
        public async Task<ActionResult<IEnumerable<CompetitionLookupDto>>> Competitions()
        {
            var data = await _context.Competitions
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CompetitionLookupDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = c.Type
                })
                .ToListAsync();

            return Ok(data);
        }
    }
}
