using System.ComponentModel.DataAnnotations;

namespace NexusStream.API.DTOs
{
    public class MfaRequestDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        public string OtpCode { get; set; } = string.Empty;
    }

    public class LoginWithMfaDTO
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
        
        public string? CaptchaToken { get; set; }
        
        public string? OtpCode { get; set; }
    }
}