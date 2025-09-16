using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using System.Linq;
using System.Threading.Tasks;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventTypesController : ControllerBase
    {
        private readonly KiqOffDbContext _context;
        public EventTypesController(KiqOffDbContext context) => _context = context;

        // GET: api/eventtypes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Your entity is MatchEventType with Id + Name only
            var rows = await _context.Set<MatchEventType>()
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .Select(t => new EventTypeDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();

            return Ok(rows);
        }
    }
}
