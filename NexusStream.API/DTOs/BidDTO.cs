using System;

namespace NexusStream.API.DTOs
{
    public class BidDTO
    {
        public int BidID { get; set; }
        public int SupplierID { get; set; }
        public string? SupplierName { get; set; }
        public int ItemID { get; set; }
        public string? ItemName { get; set; }
        public decimal BidAmount { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime SubmittedAt { get; set; }
    }
}