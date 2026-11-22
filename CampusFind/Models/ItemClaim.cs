
using System.ComponentModel.DataAnnotations;

namespace CampusFind.Models
{
    public class ItemClaim
    {
        public int ClaimId { get; set; }
        public int FoundItemId { get; set; }
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please explain why this item belongs to you.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Your message must be between 10 and 1000 characters.")]
        public string? Message { get; set; }

        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
    }
}
