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
    public class ShipmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _auditService;

        public ShipmentsController(ApplicationDbContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // GET: api/shipments
        [HttpGet]
        public async Task<IActionResult> GetAllShipments()
        {
            var shipments = await _context.Shipments
                .Include(s => s.Bid).ThenInclude(b => b!.Inventory)
                .Include(s => s.Bid).ThenInclude(b => b!.Supplier)
                .Select(s => new ShipmentDTO
                {
                    ShipmentID = s.ShipmentID,
                    TrackingNumber = s.TrackingNumber,
                    Status = s.Status,
                    DeliveryDate = s.DeliveryDate,
                    BidID = s.BidID,
                    ShippedDate = s.ShippedDate,
                    DeliveredDate = s.DeliveredDate,
                    BidInfo = s.Bid != null && s.Bid.Inventory != null && s.Bid.Supplier != null
                        ? $"{s.Bid.Inventory.ItemName} - {s.Bid.Quantity} units - {s.Bid.Supplier.CompanyName}"
                        : "N/A"
                })
                .OrderByDescending(s => s.ShipmentID)
                .ToListAsync();

            return Ok(ApiResponseDTO<List<ShipmentDTO>>.SuccessResponse(shipments));
        }

        // POST: api/shipments
        [HttpPost]
        [Authorize(Roles = "Admin,LogisticsCoordinator")]
        public async Task<IActionResult> CreateShipment([FromBody] ShipmentDTO dto)
        {
            try
            {
                var bid = await _context.Bids.FindAsync(dto.BidID);
                if (bid == null || bid.Status != "Accepted")
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Valid accepted bid required"));
                }

                var shipment = new Shipment
                {
                    TrackingNumber = dto.TrackingNumber,
                    Status = "Processing",
                    DeliveryDate = dto.DeliveryDate,
                    BidID = dto.BidID
                };

                _context.Shipments.Add(shipment);
                await _context.SaveChangesAsync();

                // FIX: Added the 6th parameter (IP Address) to match your AuditService definition
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _auditService.LogAsync(
                    userId, 
                    "SHIPMENT_CREATED", 
                    "Shipment", 
                    shipment.ShipmentID, 
                    $"Created shipment #{shipment.TrackingNumber} for Bid {shipment.BidID}",
                    HttpContext.Connection.RemoteIpAddress?.ToString() // The missing parameter
                );

                return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Shipment created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse(ex.Message));
            }
        }

        // PUT: api/shipments/{id}/status
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,LogisticsCoordinator")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var shipment = await _context.Shipments.FindAsync(id);
            if (shipment == null) return NotFound(ApiResponseDTO<object>.ErrorResponse("Shipment not found"));

            string oldStatus = shipment.Status;
            shipment.Status = status;

            if (status == "In Transit") shipment.ShippedDate = DateTime.Now;
            if (status == "Delivered") shipment.DeliveredDate = DateTime.Now;

            await _context.SaveChangesAsync();

            // FIX: Added the 6th parameter (IP Address) here as well
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _auditService.LogAsync(
                userId, 
                "SHIPMENT_STATUS_UPDATED", 
                "Shipment", 
                id, 
                $"Status changed from {oldStatus} to {status}",
                HttpContext.Connection.RemoteIpAddress?.ToString()
            );

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, $"Status updated to {status}"));
        }
    }
}