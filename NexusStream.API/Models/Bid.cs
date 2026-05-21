using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("Bids")]
    public class Bid
    {
        [Key]
        public int BidID { get; set; }
        
        [Required]
        public int UserID { get; set; }
        
        [Required]
        public int SupplierID { get; set; }
        
        [Required]
        public int ItemID { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BidAmount { get; set; }
        
        [Required]
        public int Quantity { get; set; }
        
        [MaxLength(15)]
        public string Status { get; set; } = "Pending";
        
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
        
        [ForeignKey("SupplierID")]
        public virtual Supplier? Supplier { get; set; }
        
        [ForeignKey("ItemID")]
        public virtual Inventory? Inventory { get; set; }
    }
}