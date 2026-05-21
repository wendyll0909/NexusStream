using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusStream.API.Data;
using NexusStream.API.DTOs;
using NexusStream.API.Helpers;
using NexusStream.API.Models;
using NexusStream.API.Services;
using System.Security.Claims;

namespace NexusStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _auditService;

        public UsersController(ApplicationDbContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // GET: api/users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(u => new UserResponseDTO
                {
                    UserID = u.UserID,
                    FullName = u.FullName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(ApiResponseDTO<List<UserResponseDTO>>.SuccessResponse(users));
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));
            }

            var userDto = new UserResponseDTO
            {
                UserID = user.UserID,
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return Ok(ApiResponseDTO<UserResponseDTO>.SuccessResponse(userDto));
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] RegisterDTO userDto)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));
            }

            // Check username uniqueness
            if (await _context.Users.AnyAsync(u => u.UserName == userDto.UserName && u.UserID != id))
            {
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("Username already exists"));
            }

            // Check email uniqueness
            if (await _context.Users.AnyAsync(u => u.Email == userDto.Email && u.UserID != id))
            {
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("Email already exists"));
            }

            var oldRole = user.Role;
            
            user.FullName = userDto.FullName;
            user.UserName = userDto.UserName;
            user.Email = userDto.Email;
            user.Role = userDto.Role;

            // Only update password if provided
            if (!string.IsNullOrWhiteSpace(userDto.Password) && userDto.Password.Length >= 6)
            {
                user.PasswordHash = PasswordHelper.HashPassword(userDto.Password);
            }

            await _context.SaveChangesAsync();

            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            await _auditService.LogAsync(adminId, "USER_UPDATED", "User", id,
                $"Updated user {user.UserName}. Role changed from {oldRole} to {user.Role}",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(new { user.UserID, user.UserName, user.Email, user.Role }, 
                "User updated successfully"));
        }

        // DELETE: api/users/{id} (Soft delete - deactivate)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));
            }

            // Prevent deleting yourself
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (currentUserId == id)
            {
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("You cannot delete your own account"));
            }

            user.IsActive = false;
            await _context.SaveChangesAsync();

            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            await _auditService.LogAsync(adminId, "USER_DEACTIVATED", "User", id,
                $"Deactivated user: {user.UserName}",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "User deactivated successfully"));
        }

        // PUT: api/users/{id}/activate - Reactivate user
        [HttpPut("{id}/activate")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));
            }

            user.IsActive = true;
            await _context.SaveChangesAsync();

            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            await _auditService.LogAsync(adminId, "USER_ACTIVATED", "User", id,
                $"Activated user: {user.UserName}",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "User activated successfully"));
        }

        // GET: api/users/role/{role}
        [HttpGet("role/{role}")]
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            var validRoles = new[] { "Admin", "ProcurementOfficer", "InventoryManager", "LogisticsCoordinator" };
            if (!validRoles.Contains(role))
            {
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("Invalid role specified"));
            }

            var users = await _context.Users
                .Where(u => u.Role == role && u.IsActive)
                .Select(u => new UserResponseDTO
                {
                    UserID = u.UserID,
                    FullName = u.FullName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(ApiResponseDTO<List<UserResponseDTO>>.SuccessResponse(users, 
                $"{users.Count} users found with role {role}"));
        }
    }
}