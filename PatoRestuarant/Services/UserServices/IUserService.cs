using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.ViewModels;

namespace PatoRestuarant.Services.UserServices
{
    public interface IUserService
    {
        UsersDashboardViewModel GetDashboard(string? search, string? role);
        User? GetUser(int id);
       
        void EditUser(User user);
        void RemoveUser(int id);
        bool Register(RegisterViewModel model);
        User? Login(LoginViewModel model);

    }
}
