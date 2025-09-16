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
    public class VenuesController : ControllerBase
    {
        private readonly KiqOffDbContext _context;
        public VenuesController(KiqOffDbContext context) => _context = context;

        // GET: api/Venues
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VenueDto>>> GetAll()
        {
            var data = await _context.Venues
                .AsNoTracking()
                .OrderBy(v => v.Name)
                .Select(v => new VenueDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address
                })
                .ToListAsync();

            return Ok(data);
        }

        // GET: api/Venues/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<VenueDto>> Get(int id)
        {
            var dto = await _context.Venues
                .AsNoTracking()
                .Where(v => v.Id == id)
                .Select(v => new VenueDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    Address = v.Address
                })
                .FirstOrDefaultAsync();

            return dto is null ? NotFound() : Ok(dto);
        }

        // POST: api/Venues
        [HttpPost]
        public async Task<ActionResult<VenueDto>> Create(VenueUpsertDto model)
        {
            var entity = new Venue
            {
                Name = model.Name,
                Address = model.Address
            };

            _context.Venues.Add(entity);
            await _context.SaveChangesAsync();

            var dto = new VenueDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Address = entity.Address
            };

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, dto);
        }

        // PUT: api/Venues/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, VenueUpsertDto model)
        {
            var entity = await _context.Venues.FindAsync(id);
            if (entity is null) return NotFound();

            entity.Name = model.Name;
            entity.Address = model.Address;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Venues/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Venues.FindAsync(id);
            if (entity is null) return NotFound();

            _context.Venues.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
