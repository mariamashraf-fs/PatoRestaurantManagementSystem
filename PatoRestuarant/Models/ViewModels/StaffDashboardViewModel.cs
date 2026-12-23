using PatoRestuarant.Models;

namespace PatoRestuarant.Models.ViewModels
{
    public class StaffDashboardViewModel
    {
        public IEnumerable<Employee> Staff { get; set; } = new List<Employee>();
        public int TotalStaff { get; set; }
        public int ActiveStaff { get; set; }
        public int InactiveStaff { get; set; }
        public decimal TotalPayroll { get; set; }
        public int MorningShiftCount { get; set; }
        public int EveningShiftCount { get; set; }
        public int NightShiftCount { get; set; }
        public string? SearchQuery { get; set; }
        public string? ShiftFilter { get; set; }
    }
}
