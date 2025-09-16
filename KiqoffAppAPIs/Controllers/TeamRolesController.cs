using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;
using System;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamRolesController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public TeamRolesController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/TeamRoles/by-user/5
        [HttpGet("by-user/{userId}")]
        public async Task<ActionResult<IEnumerable<TeamRoleDto>>> GetByUser(int userId)
        {
            var list = await _context.TeamRoles
                .AsNoTracking()
                .Where(tr => tr.UserId == userId)
                .Select(tr => new TeamRoleDto
                {
                    Id = tr.Id,
                    TeamId = tr.TeamId,
                    Team = new TeamLookupDto
                    {
                        Id = tr.Team.Id,
                        Name = tr.Team.Name,
                        BadgeUrl = tr.Team.BadgeUrl
                    },
                    RoleId = tr.RoleId,
                    Role = new RoleLookupDto
                    {
                        Id = tr.Role.Id,
                        Code = tr.Role.Code,
                        Name = tr.Role.Name
                    },
                    GrantedByUserId = tr.GrantedBy,
                    GrantedByFullName = _context.Users
                        .Where(u => u.Id == tr.GrantedBy)
                        .Select(u => (u.FirstName + " " + u.LastName).Trim())
                        .FirstOrDefault(),
                    CreatedAt = tr.CreatedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/TeamRoles  (grant a role)
        [HttpPost]
        public async Task<ActionResult<TeamRoleDto>> Create(TeamRoleCreateDto model)
        {
            var entity = new TeamRole
            {
                TeamId = model.TeamId,
                UserId = model.UserId,
                RoleId = model.RoleId,
                GrantedBy = model.GrantedBy,
                CreatedAt = DateTime.UtcNow
            };

            _context.TeamRoles.Add(entity);
            await _context.SaveChangesAsync();

            // Return the created item with names
            var dto = await _context.TeamRoles
                .AsNoTracking()
                .Where(tr => tr.Id == entity.Id)
                .Select(tr => new TeamRoleDto
                {
                    Id = tr.Id,
                    TeamId = tr.TeamId,
                    Team = new TeamLookupDto { Id = tr.Team.Id, Name = tr.Team.Name, BadgeUrl = tr.Team.BadgeUrl },
                    RoleId = tr.RoleId,
                    Role = new RoleLookupDto { Id = tr.Role.Id, Code = tr.Role.Code, Name = tr.Role.Name },
                    GrantedByUserId = tr.GrantedBy,
                    GrantedByFullName = _context.Users
                        .Where(u => u.Id == tr.GrantedBy)
                        .Select(u => (u.FirstName + " " + u.LastName).Trim())
                        .FirstOrDefault(),
                    CreatedAt = tr.CreatedAt
                })
                .FirstOrDefaultAsync();

            return CreatedAtAction(nameof(GetByUser), new { userId = entity.UserId }, dto);
        }

        // DELETE: api/TeamRoles/10  (revoke role)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.TeamRoles.FindAsync(id);
            if (entity == null) return NotFound();

            _context.TeamRoles.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
