using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusStream.API.Models
{
    [Table("Shipments")]
    public class Shipment
    {
        [Key]
        public int ShipmentID { get; set; }
        
        [Required]
        [MaxLength(30)]
        public string TrackingNumber { get; set; } = string.Empty;
        
        [MaxLength(20)]
        public string Status { get; set; } = "Processing";
        
        public DateTime? DeliveryDate { get; set; }
        
        [Required]
        public int BidID { get; set; }
        
        public DateTime? ShippedDate { get; set; }
        
        public DateTime? DeliveredDate { get; set; }
        
        [ForeignKey("BidID")]
        public virtual Bid? Bid { get; set; }
    }
}