using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamMembershipsController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public TeamMembershipsController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/TeamMemberships/by-user/5
        [HttpGet("by-user/{userId}")]
        public async Task<ActionResult<IEnumerable<TeamMembershipDto>>> GetByUser(int userId)
        {
            var list = await _context.TeamMemberships
                .AsNoTracking()
                .Where(tm => tm.UserId == userId)
                .Select(tm => new TeamMembershipDto
                {
                    Id = tm.Id,
                    TeamId = tm.TeamId,
                    Team = new TeamLookupDto
                    {
                        Id = tm.Team.Id,
                        Name = tm.Team.Name,
                        BadgeUrl = tm.Team.BadgeUrl
                    },
                    PrimaryPositionId = tm.PrimaryPositionId,
                    PrimaryPosition = new PositionLookupDto
                    {
                        Id = tm.PrimaryPosition.Id,
                        Code = tm.PrimaryPosition.Code,
                        Name = tm.PrimaryPosition.Name
                    },
                    JoinedAt = tm.JoinedAt,
                    LeftAt = tm.LeftAt,
                    IsActive = tm.IsActive
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/TeamMemberships/10
        [HttpGet("{id}")]
        public async Task<ActionResult<TeamMembershipDto>> GetOne(int id)
        {
            var dto = await _context.TeamMemberships
                .AsNoTracking()
                .Where(tm => tm.Id == id)
                .Select(tm => new TeamMembershipDto
                {
                    Id = tm.Id,
                    TeamId = tm.TeamId,
                    Team = new TeamLookupDto { Id = tm.Team.Id, Name = tm.Team.Name, BadgeUrl = tm.Team.BadgeUrl },
                    PrimaryPositionId = tm.PrimaryPositionId,
                    PrimaryPosition = new PositionLookupDto { Id = tm.PrimaryPosition.Id, Code = tm.PrimaryPosition.Code, Name = tm.PrimaryPosition.Name },
                    JoinedAt = tm.JoinedAt,
                    LeftAt = tm.LeftAt,
                    IsActive = tm.IsActive
                })
                .FirstOrDefaultAsync();

            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // POST: api/TeamMemberships
        [HttpPost]
        public async Task<ActionResult<TeamMembershipDto>> Create(TeamMembershipUpsertDto model)
        {
            var entity = new TeamMembership
            {
                TeamId = model.TeamId,
                UserId = model.UserId,
                PrimaryPositionId = model.PrimaryPositionId,
                JoinedAt = model.JoinedAt,
                LeftAt = model.LeftAt,
                IsActive = model.IsActive
            };

            _context.TeamMemberships.Add(entity);
            await _context.SaveChangesAsync();

            return await GetOne(entity.Id);
        }

        // PUT: api/TeamMemberships/10
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TeamMembershipUpsertDto model)
        {
            var entity = await _context.TeamMemberships.FindAsync(id);
            if (entity == null) return NotFound();

            entity.TeamId = model.TeamId;
            entity.UserId = model.UserId;
            entity.PrimaryPositionId = model.PrimaryPositionId;
            entity.JoinedAt = model.JoinedAt;
            entity.LeftAt = model.LeftAt;
            entity.IsActive = model.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/TeamMemberships/10
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.TeamMemberships.FindAsync(id);
            if (entity == null) return NotFound();

            _context.TeamMemberships.Remove(entity);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
