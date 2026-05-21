using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("AuditLogs")]
    public class AuditLog
    {
        [Key]
        public int LogID { get; set; }
        
        public int? UserID { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? Entity { get; set; }
        
        public int? EntityID { get; set; }
        
        public string? Details { get; set; }
        
        [MaxLength(45)]
        public string? IPAddress { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.Now;
        
        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
    }
}