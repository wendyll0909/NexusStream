using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("Inventory")]
    public class Inventory
    {
        [Key]
        public int ItemID { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string SKU { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string ItemName { get; set; } = string.Empty;
        
        public int StockLevel { get; set; } = 0;
        
        public int ReorderPoint { get; set; } = 10;
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
        
        [MaxLength(50)]
        public string? WarehouseLocation { get; set; }
        
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}