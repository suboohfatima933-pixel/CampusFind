namespace CampusFind.ViewModels
{
    public class AdminClaimViewModel
    {
        public int ClaimId { get; set; }
        public int FoundItemId { get; set; }
        public string FoundItemName { get; set; } = string.Empty;
        public string ClaimantName { get; set; } = string.Empty;
        public string ClaimantEmail { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}