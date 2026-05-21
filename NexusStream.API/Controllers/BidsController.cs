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
    public class BidsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _auditService;

        public BidsController(ApplicationDbContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBids()
        {
            var bids = await _context.Bids
                .Include(b => b.Supplier)
                .Include(b => b.Inventory)
                .Select(b => new BidDTO {
                    BidID = b.BidID,
                    SupplierID = b.SupplierID,
                    SupplierName = b.Supplier != null ? b.Supplier.CompanyName : "Unknown",
                    ItemID = b.ItemID,
                    ItemName = b.Inventory != null ? b.Inventory.ItemName : "Unknown",
                    BidAmount = b.BidAmount,
                    Quantity = b.Quantity,
                    Status = b.Status,
                    SubmittedAt = b.SubmittedAt
                }).OrderByDescending(b => b.SubmittedAt).ToListAsync();

            return Ok(ApiResponseDTO<List<BidDTO>>.SuccessResponse(bids));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProcurementOfficer")]
        public async Task<IActionResult> CreateBid([FromBody] BidDTO dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var bid = new Bid {
                UserID = userId,
                SupplierID = dto.SupplierID,
                ItemID = dto.ItemID,
                BidAmount = dto.BidAmount,
                Quantity = dto.Quantity,
                Status = "Pending",
                SubmittedAt = DateTime.Now
            };

            _context.Bids.Add(bid);
            await _context.SaveChangesAsync();

            // Added Audit Log
            await _auditService.LogAsync(userId, "BID_CREATED", "Bid", bid.BidID, 
                $"Submitted bid for {bid.Quantity} units of Item {bid.ItemID}", 
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Bid submitted successfully"));
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,ProcurementOfficer")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var bid = await _context.Bids.Include(b => b.Inventory).FirstOrDefaultAsync(x => x.BidID == id);
            if (bid == null) return NotFound(ApiResponseDTO<object>.ErrorResponse("Bid not found"));

            string oldStatus = bid.Status;

            // Logic: Prevent double-processing if already accepted
            if (oldStatus == "Accepted") 
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("This bid has already been accepted and processed."));

            bid.Status = status;

            // Logic: If accepted, automatically increase Inventory Stock
            if (status == "Accepted" && bid.Inventory != null)
            {
                bid.Inventory.StockLevel += bid.Quantity;
                bid.Inventory.LastUpdated = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            // Added Audit Log
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _auditService.LogAsync(userId, "BID_STATUS_UPDATED", "Bid", id, 
                $"Status changed from {oldStatus} to {status}", 
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, $"Bid {status}"));
        }
    }
}