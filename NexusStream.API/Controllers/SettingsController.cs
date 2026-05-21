using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusStream.API.DTOs;

namespace NexusStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SettingsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetSettings()
        {
            // Return settings from environment variables or defaults
            var settings = new
            {
                systemName = Environment.GetEnvironmentVariable("SYSTEM_NAME") ?? "NexusStream",
                companyLogo = Environment.GetEnvironmentVariable("COMPANY_LOGO") ?? "",
                sessionTimeout = int.Parse(Environment.GetEnvironmentVariable("SESSION_TIMEOUT") ?? "120"),
                defaultLanguage = Environment.GetEnvironmentVariable("DEFAULT_LANGUAGE") ?? "en",
                timeZone = Environment.GetEnvironmentVariable("TIME_ZONE") ?? "Asia/Manila",
                dateFormat = Environment.GetEnvironmentVariable("DATE_FORMAT") ?? "MM/DD/YYYY",
                mfaRequired = Environment.GetEnvironmentVariable("MFA_REQUIRED") ?? "all",
                passwordExpiry = int.Parse(Environment.GetEnvironmentVariable("PASSWORD_EXPIRY") ?? "90"),
                maxLoginAttempts = int.Parse(Environment.GetEnvironmentVariable("MAX_LOGIN_ATTEMPTS") ?? "5"),
                lockoutDuration = int.Parse(Environment.GetEnvironmentVariable("LOCKOUT_DURATION") ?? "15"),
                sessionWarning = int.Parse(Environment.GetEnvironmentVariable("SESSION_WARNING") ?? "5"),
                auditEnabled = bool.Parse(Environment.GetEnvironmentVariable("AUDIT_ENABLED") ?? "true"),
                lowStockThreshold = int.Parse(Environment.GetEnvironmentVariable("LOW_STOCK_THRESHOLD") ?? "10"),
                autoReorder = bool.Parse(Environment.GetEnvironmentVariable("AUTO_REORDER") ?? "false"),
                defaultWarehouse = Environment.GetEnvironmentVariable("DEFAULT_WAREHOUSE") ?? "Manila",
                valuationMethod = Environment.GetEnvironmentVariable("VALUATION_METHOD") ?? "fifo",
                lowStockAlerts = bool.Parse(Environment.GetEnvironmentVariable("LOW_STOCK_ALERTS") ?? "true"),
                dailySummary = bool.Parse(Environment.GetEnvironmentVariable("DAILY_SUMMARY") ?? "false")
            };

            return Ok(ApiResponseDTO<object>.SuccessResponse(settings));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSettings([FromBody] dynamic settings)
        {
            // In a real production app, save to database
            // For now, just return success
            // You can expand this to save to a Settings table later
            
            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Settings saved successfully"));
        }
    }
}