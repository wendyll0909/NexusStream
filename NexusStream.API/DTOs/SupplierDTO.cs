using System.ComponentModel.DataAnnotations;

namespace NexusStream.API.DTOs
{
    public class SupplierDTO
    {
        public int SupplierID { get; set; }

        [Required]
        [MaxLength(50)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ContactPerson { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        [Range(0, 5)]
        public decimal Rating { get; set; }
    }
}