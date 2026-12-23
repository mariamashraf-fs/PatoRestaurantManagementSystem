using PatoRestuarant.Models.ViewModels;

namespace PatoRestuarant.Services.HomeServices
{
    public interface IHomeService
    {
        AdminHomeViewModel GetDashboardData();
    }
}
