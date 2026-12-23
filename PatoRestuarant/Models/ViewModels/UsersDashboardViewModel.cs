using PatoRestuarant.Models;

namespace PatoRestuarant.Models.ViewModels
{
    public class UsersDashboardViewModel
    {
        public IEnumerable<User> Users { get; set; } = new List<User>();
        public int TotalUsers { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalCustomers { get; set; }
        public string? SearchQuery { get; set; }
        public string? RoleFilter { get; set; }
    }
}
