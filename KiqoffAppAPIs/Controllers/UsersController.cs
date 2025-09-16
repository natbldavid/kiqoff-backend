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
    public class UsersController : ControllerBase
    {
        private readonly KiqOffDbContext _context;

        public UsersController(KiqOffDbContext context)
        {
            _context = context;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsersDto>>> GetUsers()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Select(u => new UsersDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    DisplayPhotoUrl = u.DisplayPhotoUrl,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UsersDto>> GetUser(int id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UsersDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    DisplayPhotoUrl = u.DisplayPhotoUrl,
                    IsActive = u.IsActive
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // NEW: GET: api/Users/5/details  (aggregated view with names)
        [HttpGet("{id}/details")]
        public async Task<ActionResult<UserDetailsDto>> GetUserDetails(int id)
        {
            var dto = await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserDetailsDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    DisplayPhotoUrl = u.DisplayPhotoUrl,
                    IsActive = u.IsActive,

                    TeamMemberships = _context.TeamMemberships
                        .Where(tm => tm.UserId == u.Id)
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
                        .ToList(),

                    TeamRoles = _context.TeamRoles
                        .Where(tr => tr.UserId == u.Id)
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
                                .Where(g => g.Id == tr.GrantedBy)
                                .Select(g => (g.FirstName + " " + g.LastName).Trim())
                                .FirstOrDefault(),
                            CreatedAt = tr.CreatedAt
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, UsersDto userDto)
        {
            if (id != userDto.Id)
                return BadRequest();

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.Username = userDto.Username;
            user.FirstName = userDto.FirstName;
            user.LastName = userDto.LastName;
            user.DisplayPhotoUrl = userDto.DisplayPhotoUrl;
            user.IsActive = userDto.IsActive;

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Users.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<UsersDto>> PostUser(UsersDto userDto)
        {
            var user = new User
            {
                Username = userDto.Username,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                DisplayPhotoUrl = userDto.DisplayPhotoUrl,
                IsActive = userDto.IsActive
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var resultDto = new UsersDto
            {
                Id = user.Id,
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DisplayPhotoUrl = user.DisplayPhotoUrl,
                IsActive = user.IsActive
            };

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, resultDto);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
