using System;

namespace NexusStream.API.DTOs
{
    public class ShipmentDTO
    {
        public int ShipmentID { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Processing";
        public DateTime? DeliveryDate { get; set; }
        public int BidID { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public string? BidInfo { get; set; } // Displays Item Name + Supplier
    }
}