using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusStream.API.Data;
using NexusStream.API.DTOs;
using NexusStream.API.Helpers;
using System.Security.Claims;
using BCrypt.Net;

namespace NexusStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));

            return Ok(ApiResponseDTO<object>.SuccessResponse(new
            {
                user.UserID,
                user.FullName,
                user.UserName,
                user.Email,
                user.Role,
                user.IsActive,
                user.CreatedAt
            }));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDTO dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));

            // Update basic info
            user.FullName = dto.FullName;
            user.Email = dto.Email;

            // Update password if provided
            if (!string.IsNullOrEmpty(dto.NewPassword))
            {
                if (string.IsNullOrEmpty(dto.CurrentPassword))
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Current password is required to change password"));

                if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Current password is incorrect"));

                if (dto.NewPassword.Length < 6)
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("New password must be at least 6 characters"));

                user.PasswordHash = PasswordHelper.HashPassword(dto.NewPassword);
            }

            await _context.SaveChangesAsync();

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Profile updated successfully"));
        }
    }

    public class UpdateProfileDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
    }
}