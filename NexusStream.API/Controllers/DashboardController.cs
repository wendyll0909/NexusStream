using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusStream.API.Data;
using NexusStream.API.DTOs;
using System.Security.Claims;

namespace NexusStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int userId = int.Parse(userIdStr ?? "0");

            // 1. Calculate base database metrics required by frontend
            var totalInventoryItems = await _context.Inventory.CountAsync();
            var totalSuppliers = await _context.Suppliers.CountAsync(s => s.IsActive);
            var totalInventoryValue = await _context.Inventory.SumAsync(i => i.StockLevel * i.UnitPrice);
            
            // Low Stock Items (retained from your existing logic)
            var lowStockCount = await _context.Inventory.CountAsync(i => i.StockLevel <= i.ReorderPoint);

            // 2. Dynamic SKU-based Category Distribution calculation from your logic
            var inventoryItems = await _context.Inventory.ToListAsync();
            var categoryDistribution = new Dictionary<string, int>();
            foreach (var item in inventoryItems)
            {
                var category = item.SKU.Split('-')[0]; // ELEC, FURN, GROC, etc.
                if (categoryDistribution.ContainsKey(category))
                    categoryDistribution[category] += item.StockLevel;
                else
                    categoryDistribution[category] = item.StockLevel;
            }

            // 3. Fetch Recent Inventory (merged properties to fulfill frontend + keeping ItemID if needed)
            var recentInventory = await _context.Inventory
                .OrderByDescending(i => i.LastUpdated)
                .Take(10) // Frontend requested 10 items instead of 5
                .Select(i => new { i.ItemID, i.SKU, i.ItemName, i.StockLevel })
                .ToListAsync();

            // 4. Role-Specific Metrics from your existing backend logic
            var procurement = new
            {
                PendingBids = await _context.Bids.CountAsync(b => b.Status == "Pending"),
                TotalBidsValue = await _context.Bids.Where(b => b.Status == "Pending").SumAsync(b => b.BidAmount)
            };

            var logistics = new
            {
                ActiveShipments = await _context.Shipments.CountAsync(s => s.Status != "Delivered" && s.Status != "Cancelled"),
                InTransit = await _context.Shipments.CountAsync(s => s.Status == "In Transit")
            };

            // Build payload exactly as frontend properties demand (using lowercase/camelCase names)
            var payload = new
            {
                totalInventoryItems,
                totalSuppliers,
                totalInventoryValue,
                lowStockCount, // Kept for backend utility
                categoryDistribution,
                recentInventory,
                procurement,
                logistics
            };

            return Ok(ApiResponseDTO<object>.SuccessResponse(payload));
        }

        [HttpGet("alerts")]
        public async Task<IActionResult> GetLowStockAlerts()
        {
            // Merged properties: uses exact frontend string formatting while maintaining extra metadata strings
            var lowStockItems = await _context.Inventory
                .Where(i => i.StockLevel <= i.ReorderPoint)
                .Select(i => new 
                 { 
                     type = "Low Stock Alert", 
                     message = $"{i.ItemName} (SKU: {i.SKU}) has only {i.StockLevel} units remaining. Reorder point is {i.ReorderPoint}.",
                     severity = "High",
                     itemID = i.ItemID
                 })
                .ToListAsync();

            return Ok(ApiResponseDTO<object>.SuccessResponse(lowStockItems));
        }
    }
}