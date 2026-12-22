
namespace CampusFind.ViewModels
{
    public class AdminLostItemViewModel
    {
        public int LostItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime LostDate { get; set; }
        public string? ImagePath { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
    }
}
