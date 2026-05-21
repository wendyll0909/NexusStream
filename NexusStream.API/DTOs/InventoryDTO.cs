using System.ComponentModel.DataAnnotations;

namespace NexusStream.API.DTOs
{
    public class InventoryDTO
    {
        public int ItemID { get; set; }

        [Required(ErrorMessage = "SKU is required")]
        [MaxLength(20, ErrorMessage = "SKU cannot exceed 20 characters")]
        [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "SKU can only contain letters, numbers, and hyphens")]
        public string SKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "Item name is required")]
        [MaxLength(50, ErrorMessage = "Item name cannot exceed 50 characters")]
        public string ItemName { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "Stock level cannot be negative")]
        public int StockLevel { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Reorder point cannot be negative")]
        public int ReorderPoint { get; set; }

        [Required(ErrorMessage = "Unit price is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Unit price must be between 0.01 and 999,999.99")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Unit price must have at most 2 decimal places")]
        public decimal UnitPrice { get; set; }

        [MaxLength(50, ErrorMessage = "Warehouse location cannot exceed 50 characters")]
        public string? WarehouseLocation { get; set; }
    }
}