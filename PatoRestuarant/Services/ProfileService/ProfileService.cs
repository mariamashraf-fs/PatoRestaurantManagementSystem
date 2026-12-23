using PatoRestuarant.Models;
using PatoRestuarant.Repositories.ProfileRepository;
using PatoRestuarant.Services.ProfileService;
using PatoRestuarant.ViewModels;

namespace PatoRestuarant.Services.ProfileService
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;

        public ProfileService(IProfileRepository profileRepository)
        {
            _profileRepository = profileRepository;
        }

        public UserProfileViewModel? GetUserProfile(int userId)
        {
            var user = _profileRepository.GetById(userId);
            if (user == null)
            {
                return null;
            }
            return new UserProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Role = user.Role
            };
        }

        public bool UpdateUserProfile(UserProfileViewModel userProfile, int userId)
        {
            var user = _profileRepository.GetById(userId);
            if (user == null)
            {
                return false;
            }
            user.FullName = userProfile.FullName;
            user.Email = userProfile.Email;
            user.PhoneNumber = userProfile.PhoneNumber;
            return _profileRepository.Update(user);
        }

        public bool ChangePassword(ChangePasswordViewModel changePassword, int userId)
        {
            var user = _profileRepository.GetById(userId);
            if (user == null)
            {
                return false;
            }

            user.PasswordHash = changePassword.NewPassword;
            _profileRepository.Update(user);
            return true;
        }

        public bool DeleteUserProfile(int userId)
        {
            var user = _profileRepository.GetById(userId);
            if (user == null)
            {
                return false;
            }

            return _profileRepository.Delete(user);
        }

        public bool IsUserLoggedIn(int? userId)
        {
            if (userId == null || userId <= 0)
            {
                return false;
            }

            var user = _profileRepository.GetById(userId.Value);
            return user != null;
        }
    }
}