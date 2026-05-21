using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusStream.API.Data;
using NexusStream.API.Helpers;
using NexusStream.API.Models;

namespace NexusStream.API.Controllers
{
    [Route("api/debug")]
    [ApiController]
    public class DebugController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DebugController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("fixadmin")]
        public async Task<IActionResult> FixAdmin()
        {
            var password = "admin123";
            var hash = PasswordHelper.HashPassword(password);
            
            // Find existing admin
            var admin = await _context.Users.FirstOrDefaultAsync(u => u.UserName == "admin");
            
            if (admin != null)
            {
                admin.PasswordHash = hash;
                await _context.SaveChangesAsync();
                return Ok(new { 
                    message = "Admin password updated successfully", 
                    username = "admin", 
                    password = password,
                    hash = hash 
                });
            }
            
            // Create new admin if doesn't exist
            var newAdmin = new User
            {
                FullName = "System Administrator",
                UserName = "admin",
                Role = "Admin",
                Email = "admin@nexusstream.com",
                PasswordHash = hash,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            
            _context.Users.Add(newAdmin);
            await _context.SaveChangesAsync();
            
            return Ok(new { 
                message = "Admin created successfully", 
                username = "admin", 
                password = password,
                hash = hash 
            });
        }

        [HttpGet("check")]
        public async Task<IActionResult> Check()
        {
            var users = await _context.Users
                .Select(u => new { u.UserID, u.UserName, u.Role, u.Email })
                .ToListAsync();
            
            return Ok(new { 
                databaseConnected = true, 
                userCount = users.Count,
                users = users 
            });
        }
    }
}