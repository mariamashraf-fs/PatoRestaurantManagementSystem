using PatoRestuarant.ViewModels;

namespace PatoRestuarant.Services.ProfileService
{
    public interface IProfileService
    {
        UserProfileViewModel? GetUserProfile(int userId);
        bool UpdateUserProfile(UserProfileViewModel userProfile, int userId);
        bool ChangePassword(ChangePasswordViewModel changePassword, int userId);
        bool DeleteUserProfile(int userId);
        bool IsUserLoggedIn(int? userId);
    }
}