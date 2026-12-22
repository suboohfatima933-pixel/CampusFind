
namespace CampusFind.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalLostItems { get; set; }
        public int TotalFoundItems { get; set; }
        public int TotalClaims { get; set; }
        public int PendingClaims { get; set; }
    }
}
