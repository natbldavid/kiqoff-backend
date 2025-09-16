using Microsoft.AspNetCore.Mvc;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using Microsoft.EntityFrameworkCore;

namespace KiqoffAppAPIs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeasonsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public SeasonsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/seasons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeasonDTO>>> GetSeasons()
        {
            var seasons = await _context.Seasons
                .Select(s => new SeasonDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    StartDate = s.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = s.EndDate.ToString("yyyy-MM-dd")
                })
                .ToListAsync();

            return Ok(seasons);
        }
    }
}
