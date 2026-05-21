using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusStream.API.Data;
using NexusStream.API.Models;
using NexusStream.API.DTOs;

namespace NexusStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AuditController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogs()
        {
            try
            {
                var logs = await _context.AuditLogs
                    .OrderByDescending(x => x.Timestamp)
                    .Take(200) 
                    .Select(log => new
                    {
                        // Map to frontend expected property names
                        timestamp = log.Timestamp,
                        action = log.Action,
                        entity = log.Entity,
                        entityId = log.EntityID,
                        details = log.Details,
                        ipAddress = log.IPAddress
                    })
                    .ToListAsync();

                return Ok(ApiResponseDTO<object>.SuccessResponse(logs, $"Found {logs.Count} audit logs"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Error fetching logs: {ex.Message}"));
            }
        }
    }
}