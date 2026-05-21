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
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtHelper _jwtHelper;
        private readonly AuditService _auditService;
        private readonly EmailService _emailService;
        private readonly OtpService _otpService;
        private readonly CaptchaService _captchaService;

        // Temporary storage for login sessions awaiting MFA
        private static readonly Dictionary<string, PendingLoginSession> _pendingLogins = new();

        public AuthController(
            ApplicationDbContext context,
            JwtHelper jwtHelper,
            AuditService auditService,
            EmailService emailService,
            OtpService otpService,
            CaptchaService captchaService)
        {
            _context = context;
            _jwtHelper = jwtHelper;
            _auditService = auditService;
            _emailService = emailService;
            _otpService = otpService;
            _captchaService = captchaService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginWithMfaDTO loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Invalid login data"));
                }

                // Step 1: Verify Captcha
                if (!await _captchaService.VerifyCaptchaAsync(loginDto.CaptchaToken ?? ""))
                {
                    await _auditService.LogAsync(null, "LOGIN_FAILED_CAPTCHA", "Auth", null,
                        $"Captcha failed for user: {loginDto.UserName}",
                        HttpContext.Connection.RemoteIpAddress?.ToString());
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Captcha verification failed. Please try again."));
                }

                // Step 2: Verify credentials
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == loginDto.UserName);

                if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    await _auditService.LogAsync(null, "LOGIN_FAILED", "Auth", null,
                        $"Failed login attempt for user: {loginDto.UserName}",
                        HttpContext.Connection.RemoteIpAddress?.ToString());
                    return Unauthorized(ApiResponseDTO<object>.ErrorResponse("Invalid username or password"));
                }

                if (!user.IsActive)
                {
                    return StatusCode(403, ApiResponseDTO<object>.ErrorResponse("Account is deactivated. Contact Admin."));
                }

                // Step 3: Check if MFA code is provided
                if (!string.IsNullOrEmpty(loginDto.OtpCode))
                {
                    // Verify MFA code
                    var userId = user.UserID.ToString();
                    if (!_otpService.ValidateOtp(userId, loginDto.OtpCode))
                    {
                        await _auditService.LogAsync(user.UserID, "LOGIN_FAILED_MFA", "Auth", user.UserID,
                            $"Invalid MFA code for user: {user.UserName}",
                            HttpContext.Connection.RemoteIpAddress?.ToString());
                        return Unauthorized(ApiResponseDTO<object>.ErrorResponse("Invalid or expired verification code"));
                    }

                    // MFA verified - generate final token
                    var token = _jwtHelper.GenerateToken(user);

                    await _auditService.LogAsync(user.UserID, "LOGIN_SUCCESS_MFA", "Auth", user.UserID,
                        $"User {user.UserName} logged in successfully with MFA",
                        HttpContext.Connection.RemoteIpAddress?.ToString());

                    var userResponse = new
                    {
                        user.UserID,
                        user.FullName,
                        user.UserName,
                        user.Role
                    };

                    return Ok(ApiResponseDTO<object>.SuccessResponse(new { token, user = userResponse }, "Login successful"));
                }

                // Step 4: No MFA code - send OTP and require verification
                // Generate and send OTP
                var otpCode = _otpService.GenerateOtp(user.UserID.ToString());
                var emailSent = await _emailService.SendOtpEmailAsync(user.Email, otpCode);

                if (!emailSent)
                {
                    // Fallback: For development, return the OTP in response (remove in production)
                    return Ok(ApiResponseDTO<object>.SuccessResponse(new
                    {
                        requiresMfa = true,
                        userId = user.UserID,
                        message = "MFA required. Check your email for verification code."
                    }, "MFA required"));
                }

                return Ok(ApiResponseDTO<object>.SuccessResponse(new
                {
                    requiresMfa = true,
                    userId = user.UserID,
                    message = "Verification code sent to your email. Please enter it to complete login."
                }, "MFA required"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Server error: {ex.Message}"));
            }
        }

        // POST: api/auth/verify-mfa
        [HttpPost("verify-mfa")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyMfa([FromBody] MfaRequestDTO mfaDto)
        {
            try
            {
                var user = await _context.Users.FindAsync(int.Parse(mfaDto.UserId));
                if (user == null)
                {
                    return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));
                }

                if (!_otpService.ValidateOtp(mfaDto.UserId, mfaDto.OtpCode))
                {
                    return Unauthorized(ApiResponseDTO<object>.ErrorResponse("Invalid or expired verification code"));
                }

                var token = _jwtHelper.GenerateToken(user);

                await _auditService.LogAsync(user.UserID, "LOGIN_SUCCESS_MFA", "Auth", user.UserID,
                    $"User {user.UserName} logged in successfully with MFA",
                    HttpContext.Connection.RemoteIpAddress?.ToString());

                var userResponse = new
                {
                    user.UserID,
                    user.FullName,
                    user.UserName,
                    user.Role
                };

                return Ok(ApiResponseDTO<object>.SuccessResponse(new { token, user = userResponse }, "Login successful"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Server error: {ex.Message}"));
            }
        }

        // POST: api/auth/register
        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse(
                        "Invalid registration data",
                        ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                if (await _context.Users.AnyAsync(u => u.UserName == registerDto.UserName))
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Username already exists"));
                }

                if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Email already exists"));
                }

                var validRoles = new[] { "Admin", "ProcurementOfficer", "InventoryManager", "LogisticsCoordinator" };
                if (!validRoles.Contains(registerDto.Role))
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Invalid role specified"));
                }

                var user = new User
                {
                    FullName = registerDto.FullName,
                    UserName = registerDto.UserName,
                    Email = registerDto.Email,
                    Role = registerDto.Role,
                    PasswordHash = PasswordHelper.HashPassword(registerDto.Password),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                await _auditService.LogAsync(currentUserId, "USER_REGISTERED", "User", user.UserID,
                    $"Created new user: {user.UserName} with role {user.Role}",
                    HttpContext.Connection.RemoteIpAddress?.ToString());

                return Ok(ApiResponseDTO<object>.SuccessResponse(new
                {
                    user.UserID,
                    user.FullName,
                    user.UserName,
                    user.Email,
                    user.Role
                }, "User registered successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Internal server error: {ex.Message}"));
            }
        }

        // POST: api/auth/temp-register
        [HttpPost("temp-register")]
        [AllowAnonymous]
        public async Task<IActionResult> TempRegister([FromBody] RegisterDTO registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse(
                        "Invalid registration data",
                        ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
                }

                if (await _context.Users.AnyAsync(u => u.UserName == registerDto.UserName))
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Username already exists"));
                }

                if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Email already exists"));
                }

                var user = new User
                {
                    FullName = registerDto.FullName,
                    UserName = registerDto.UserName,
                    Email = registerDto.Email,
                    Role = "Admin",
                    PasswordHash = PasswordHelper.HashPassword(registerDto.Password),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return Ok(ApiResponseDTO<object>.SuccessResponse(new
                {
                    user.UserID,
                    user.FullName,
                    user.UserName,
                    user.Email,
                    user.Role,
                    message = "User created successfully! Use these credentials to login."
                }, "Temporary registration successful"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Internal server error: {ex.Message}"));
            }
        }

        // POST: api/auth/logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var userName = User.Identity?.Name ?? "Unknown";

            await _auditService.LogAsync(userId, "LOGOUT", "Auth", userId,
                $"User {userName} logged out",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(new { }, "Logout successful"));
        }

        // GET: api/auth/me
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("User not found"));
            }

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

        private class PendingLoginSession
        {
            public int UserId { get; set; }
            public DateTime ExpiresAt { get; set; }
        }
    }
}