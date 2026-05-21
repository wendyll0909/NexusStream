using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("Suppliers")]
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string CompanyName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string ContactPerson { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string ContactEmail { get; set; } = string.Empty;
        
        [MaxLength(20)]
        public string? Phone { get; set; }
        
        [Range(0, 5)]
        [Column(TypeName = "decimal(3,2)")] 
        public decimal Rating { get; set; } = 0;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}