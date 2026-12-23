using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Repositories.UserRepositories;
using PatoRestuarant.ViewModels;

namespace PatoRestuarant.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public UsersDashboardViewModel GetDashboard(string? search, string? role)
        {
            var query = _userRepository.GetAll().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string s = search.Trim().ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(s) ||
                                         (u.Email != null && u.Email.ToLower().Contains(s)) ||
                                         (u.PhoneNumber != null && u.PhoneNumber.Contains(s)));
            }

            if (!string.IsNullOrWhiteSpace(role) && role != "All")
            {
                query = query.Where(u => u.Role == role);
            }

            var users = query.OrderByDescending(u => u.CreatedAt).ToList();

            return new UsersDashboardViewModel
            {
                Users = users,
                TotalUsers = query.Count(),
                TotalAdmins = query.Count(u => u.Role == "Admin"),
                TotalEmployees = query.Count(u => u.Role == "Employee"),
                TotalCustomers = query.Count(u => u.Role == "Customer"),
                SearchQuery = search,
                RoleFilter = role
            };
        }

        public User? GetUser(int id) => _userRepository.GetById(id);


        public void EditUser(User user) => _userRepository.Update(user);

        public void RemoveUser(int id)
        {
            var user = _userRepository.GetById(id);
            if (user != null)
            {
                _userRepository.Delete(user);
            }
        }



        public bool Register(RegisterViewModel model)
        {
            var existingUser = _userRepository.GetByEmail(model.Email);
            if (existingUser != null)
            {
                return false;
            }

            var newUser = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                PasswordHash = model.Password,
                Role = "Customer",
                CreatedAt = DateTime.Now
            };

            _userRepository.Add(newUser);
            return true;
        }

        public User? Login(LoginViewModel model)
        {
            var user = _userRepository.GetByEmail(model.Email);

            if (user != null && user.PasswordHash == model.Password)
            {
                return user;
            }

            return null;
        }

    }

}
