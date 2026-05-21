using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserID { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string FullName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(25)]
        public string Role { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(25)]
        public string UserName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}