using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusStream.API.Data;
using NexusStream.API.DTOs;
using NexusStream.API.Models;
using NexusStream.API.Services;
using System.Security.Claims;

namespace NexusStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _auditService;

        public InventoryController(ApplicationDbContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInventory()
        {
            var inventory = await _context.Inventory
                .Select(i => new InventoryDTO
                {
                    ItemID = i.ItemID,
                    SKU = i.SKU,
                    ItemName = i.ItemName,
                    StockLevel = i.StockLevel,
                    ReorderPoint = i.ReorderPoint,
                    UnitPrice = i.UnitPrice,
                    WarehouseLocation = i.WarehouseLocation
                }).ToListAsync();

            return Ok(ApiResponseDTO<List<InventoryDTO>>.SuccessResponse(inventory));
        }

        // Dashboard Alert Endpoint
        [HttpGet("lowstock")]
        public async Task<IActionResult> GetLowStockItems()
        {
            var lowStockItems = await _context.Inventory
                .Where(i => i.StockLevel <= i.ReorderPoint)
                .Select(i => new InventoryDTO
                {
                    ItemID = i.ItemID,
                    SKU = i.SKU,
                    ItemName = i.ItemName,
                    StockLevel = i.StockLevel,
                    ReorderPoint = i.ReorderPoint,
                    UnitPrice = i.UnitPrice,
                    WarehouseLocation = i.WarehouseLocation
                }).ToListAsync();

            return Ok(ApiResponseDTO<List<InventoryDTO>>.SuccessResponse(lowStockItems, $"{lowStockItems.Count} items need attention"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInventoryById(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound(ApiResponseDTO<object>.ErrorResponse("Not found"));
            return Ok(ApiResponseDTO<InventoryDTO>.SuccessResponse(new InventoryDTO
            {
                ItemID = item.ItemID,
                SKU = item.SKU,
                ItemName = item.ItemName,
                StockLevel = item.StockLevel,
                ReorderPoint = item.ReorderPoint,
                UnitPrice = item.UnitPrice,
                WarehouseLocation = item.WarehouseLocation
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,InventoryManager")]
        public async Task<IActionResult> CreateInventory([FromBody] InventoryDTO dto)
        {
            var sanitizer = new SanitizationService();

            // Sanitize string inputs
            dto.SKU = sanitizer.SanitizeInput(dto.SKU);
            dto.ItemName = sanitizer.SanitizeInput(dto.ItemName);
            dto.WarehouseLocation = sanitizer.SanitizeInput(dto.WarehouseLocation);

            // Check for SQL injection patterns
            if (sanitizer.HasSqlInjectionPatterns(dto.SKU) || sanitizer.HasSqlInjectionPatterns(dto.ItemName))
            {
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("Input contains invalid characters"));
            }

            if (await _context.Inventory.AnyAsync(i => i.SKU == dto.SKU))
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("SKU already exists"));

            var item = new Inventory
            {
                SKU = dto.SKU,
                ItemName = dto.ItemName,
                StockLevel = dto.StockLevel,
                ReorderPoint = dto.ReorderPoint,
                UnitPrice = dto.UnitPrice,
                WarehouseLocation = dto.WarehouseLocation,
                LastUpdated = DateTime.Now
            };

            _context.Inventory.Add(item);
            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _auditService.LogAsync(userId, "INVENTORY_CREATED", "Inventory", item.ItemID,
                $"Created {item.SKU}", HttpContext.Connection.RemoteIpAddress?.ToString());

            dto.ItemID = item.ItemID;
            return Ok(ApiResponseDTO<InventoryDTO>.SuccessResponse(dto, "Created successfully"));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,InventoryManager")]
        public async Task<IActionResult> UpdateInventory(int id, [FromBody] InventoryDTO dto)
        {
            var sanitizer = new SanitizationService();

            dto.SKU = sanitizer.SanitizeInput(dto.SKU);
            dto.ItemName = sanitizer.SanitizeInput(dto.ItemName);
            dto.WarehouseLocation = sanitizer.SanitizeInput(dto.WarehouseLocation);

            var item = await _context.Inventory.FindAsync(id);
            if (item == null)
                return NotFound(ApiResponseDTO<object>.ErrorResponse("Item not found"));

            item.SKU = dto.SKU;
            item.ItemName = dto.ItemName;
            item.StockLevel = dto.StockLevel;
            item.ReorderPoint = dto.ReorderPoint;
            item.UnitPrice = dto.UnitPrice;
            item.WarehouseLocation = dto.WarehouseLocation;
            item.LastUpdated = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(ApiResponseDTO<InventoryDTO>.SuccessResponse(dto, "Updated successfully"));
        }

        // POST: api/inventory/sync-warehouse
        [HttpPost("sync-warehouse")]
        [Authorize(Roles = "Admin,InventoryManager")]
        public async Task<IActionResult> SyncWarehouse([FromBody] WarehouseSyncDTO syncDto)
        {
            try
            {
                // This is a simulation - in real app, you'd sync with external warehouse system
                var itemsInWarehouse = await _context.Inventory
                    .Where(i => i.WarehouseLocation == syncDto.Warehouse)
                    .ToListAsync();

                // Simulate sync by updating LastUpdated timestamp
                foreach (var item in itemsInWarehouse)
                {
                    item.LastUpdated = DateTime.Now;
                }
                await _context.SaveChangesAsync();

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _auditService.LogAsync(userId, "WAREHOUSE_SYNC", "Inventory", 0,
                    $"Synchronized warehouse: {syncDto.Warehouse}. Updated {itemsInWarehouse.Count} items",
                    HttpContext.Connection.RemoteIpAddress?.ToString());

                return Ok(ApiResponseDTO<object>.SuccessResponse(
                    new { syncedCount = itemsInWarehouse.Count, warehouse = syncDto.Warehouse },
                    $"Successfully synced {itemsInWarehouse.Count} items from {syncDto.Warehouse}"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Sync failed: {ex.Message}"));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound(ApiResponseDTO<object>.ErrorResponse("Not found"));
            _context.Inventory.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Deleted successfully"));
        }
    }
}