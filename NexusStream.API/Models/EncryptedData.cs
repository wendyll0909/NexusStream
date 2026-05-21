using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("EncryptedData")]
    public class EncryptedData
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string EntityType { get; set; } = string.Empty; // e.g., "User", "Supplier"
        
        [Required]
        public int EntityId { get; set; }
        
        [Required]
        public string FieldName { get; set; } = string.Empty; // e.g., "SSN", "CreditCard"
        
        [Required]
        public string EncryptedValue { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime? UpdatedAt { get; set; }
    }
}