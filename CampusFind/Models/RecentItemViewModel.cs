
namespace CampusFind.Models
{
    public class RecentItemViewModel
    {
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
    }
}
