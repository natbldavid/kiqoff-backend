using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using KiqoffAppAPIs.Models;
using KiqoffAppAPIs.DTOs;

namespace KiqoffAppAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly KiqOffDbContext _context;
        private readonly IPasswordHasher<AuthUser> _passwordHasher;

        public AuthController(KiqOffDbContext context, IPasswordHasher<AuthUser> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // POST: api/Auth/RegisterPassword
        [HttpPost("RegisterPassword")]
        public async Task<IActionResult> RegisterPassword(AuthUserCreateDto dto)
        {
            var authUser = await _context.AuthUsers
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.UserId == dto.UserId);

            if (authUser == null)
            {
                // Create AuthUser row if it doesn’t exist yet
                authUser = new AuthUser { UserId = dto.UserId };
                _context.AuthUsers.Add(authUser);
            }

            // Hash and save the password
            authUser.PasswordHash = _passwordHasher.HashPassword(authUser, dto.Password);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password registered successfully" });
        }

        // POST: api/Auth/Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login(AuthUserLoginDto dto)
        {
            var authUser = await _context.AuthUsers
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.User.Username == dto.Username);

            if (authUser == null)
                return Unauthorized(new { message = "Invalid username or password" });

            var result = _passwordHasher.VerifyHashedPassword(authUser, authUser.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Invalid username or password" });

            // Update last login timestamp
            authUser.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var userDto = new
            {
                authUser.User.Id,
                authUser.User.Username,
                authUser.User.FirstName,
                authUser.User.LastName,
                authUser.User.DisplayPhotoUrl
            };

            return Ok(userDto);
        }
    }
}
