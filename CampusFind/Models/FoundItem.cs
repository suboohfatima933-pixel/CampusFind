
namespace CampusFind.Models
{
    public class FoundItem
    {
        public int FoundItemId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime FoundDate { get; set; }
        public string? ImagePath { get; set; }
        public string Status { get; set; } = "Available";
        public DateTime CreatedAt { get; set; }
    }
}
