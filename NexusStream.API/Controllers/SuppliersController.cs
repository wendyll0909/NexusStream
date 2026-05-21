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
    public class SuppliersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuditService _auditService;

        public SuppliersController(ApplicationDbContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var suppliers = await _context.Suppliers
                .Where(s => s.IsActive)
                .Select(s => new SupplierDTO
                {
                    SupplierID = s.SupplierID,
                    CompanyName = s.CompanyName,
                    ContactPerson = s.ContactPerson,
                    ContactEmail = s.ContactEmail,
                    Phone = s.Phone,
                    Rating = s.Rating
                })
                .ToListAsync();

            return Ok(ApiResponseDTO<List<SupplierDTO>>.SuccessResponse(suppliers));
        }

        // GET: api/suppliers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            
            if (supplier == null || !supplier.IsActive)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("Supplier not found"));
            }

            var supplierDto = new SupplierDTO
            {
                SupplierID = supplier.SupplierID,
                CompanyName = supplier.CompanyName,
                ContactPerson = supplier.ContactPerson,
                ContactEmail = supplier.ContactEmail,
                Phone = supplier.Phone,
                Rating = supplier.Rating
            };

            return Ok(ApiResponseDTO<SupplierDTO>.SuccessResponse(supplierDto));
        }

        // POST: api/suppliers
        [HttpPost]
        [Authorize(Roles = "Admin,ProcurementOfficer")]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierDTO supplierDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Invalid data"));
                }

                // Check if email exists
                if (await _context.Suppliers.AnyAsync(s => s.ContactEmail == supplierDto.ContactEmail))
                {
                    return BadRequest(ApiResponseDTO<object>.ErrorResponse("Email already registered"));
                }

                var supplier = new Supplier
                {
                    CompanyName = supplierDto.CompanyName,
                    ContactPerson = supplierDto.ContactPerson,
                    ContactEmail = supplierDto.ContactEmail,
                    Phone = supplierDto.Phone,
                    Rating = supplierDto.Rating,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _auditService.LogAsync(userId, "SUPPLIER_CREATED", "Supplier", supplier.SupplierID,
                    $"Created new supplier: {supplier.CompanyName}", 
                    HttpContext.Connection.RemoteIpAddress?.ToString());

                supplierDto.SupplierID = supplier.SupplierID;
                return Ok(ApiResponseDTO<SupplierDTO>.SuccessResponse(supplierDto, "Supplier created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseDTO<object>.ErrorResponse($"Error: {ex.Message}"));
            }
        }

        // PUT: api/suppliers/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProcurementOfficer")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] SupplierDTO supplierDto)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            
            if (supplier == null || !supplier.IsActive)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("Supplier not found"));
            }

            supplier.CompanyName = supplierDto.CompanyName;
            supplier.ContactPerson = supplierDto.ContactPerson;
            supplier.ContactEmail = supplierDto.ContactEmail;
            supplier.Phone = supplierDto.Phone;
            supplier.Rating = supplierDto.Rating;

            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _auditService.LogAsync(userId, "SUPPLIER_UPDATED", "Supplier", id,
                $"Updated supplier: {supplier.CompanyName}", 
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<SupplierDTO>.SuccessResponse(supplierDto, "Supplier updated successfully"));
        }

        // PUT: api/suppliers/{id}/rating
        [HttpPut("{id}/rating")]
        [Authorize(Roles = "Admin,ProcurementOfficer")]
        public async Task<IActionResult> UpdateRating(int id, [FromBody] RatingDTO ratingDto)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null || !supplier.IsActive)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("Supplier not found"));
            }

            if (ratingDto.Rating < 0 || ratingDto.Rating > 5)
            {
                return BadRequest(ApiResponseDTO<object>.ErrorResponse("Rating must be between 0 and 5"));
            }

            supplier.Rating = ratingDto.Rating;
            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _auditService.LogAsync(userId, "SUPPLIER_RATED", "Supplier", id,
                $"Updated rating to {ratingDto.Rating}. Notes: {ratingDto.Notes ?? "N/A"}",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Rating updated successfully"));
        }

        // DELETE: api/suppliers/{id} - Soft delete
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            
            if (supplier == null)
            {
                return NotFound(ApiResponseDTO<object>.ErrorResponse("Supplier not found"));
            }

            supplier.IsActive = false;
            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _auditService.LogAsync(userId, "SUPPLIER_DELETED", "Supplier", id,
                $"Soft deleted supplier: {supplier.CompanyName}", 
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Ok(ApiResponseDTO<object>.SuccessResponse(null, "Supplier deleted successfully"));
        }

        // GET: api/suppliers/ratings/top
        [HttpGet("ratings/top")]
        public async Task<IActionResult> GetTopRatedSuppliers()
        {
            var topSuppliers = await _context.Suppliers
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.Rating)
                .Take(5)
                .Select(s => new SupplierDTO
                {
                    SupplierID = s.SupplierID,
                    CompanyName = s.CompanyName,
                    ContactPerson = s.ContactPerson,
                    ContactEmail = s.ContactEmail,
                    Rating = s.Rating
                })
                .ToListAsync();

            return Ok(ApiResponseDTO<List<SupplierDTO>>.SuccessResponse(topSuppliers));
        }
    }
}