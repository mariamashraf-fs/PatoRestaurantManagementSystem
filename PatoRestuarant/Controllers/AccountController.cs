using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.MessageServices;
using PatoRestuarant.Services.ReservationServices;
using PatoRestuarant.Services.ReviewServices;
using PatoRestuarant.ViewModels;

namespace PatoRestuarant.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IReservationService _reservationService;
        private readonly IReviewService _reviewService;
        private readonly IMessageService _messageService;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IReservationService reservationService, IReviewService reviewService, IMessageService messageService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _reservationService = reservationService;
            _reviewService = reviewService;
            _messageService = messageService;
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Role = "Customer"
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Customer");
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("Email", "This email address is not registered.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "This account has been locked out due to multiple failed login attempts.");
                return View(model);
            }

            ModelState.AddModelError("Password", "Incorrect password. Please try again.");
            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Index (Profile)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userRole = roles.FirstOrDefault() ?? "Customer";

            int userIdInt = user.Id;

            var model = new UserProfileViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Role = userRole,
                CurrentReservations = _reservationService.GetActiveUserReservations(userIdInt),
                ReservationHistory = _reservationService.GetUserReservationHistory(userIdInt),
                MyReviews = _reviewService.GetUserReviews(userIdInt),
                MyMessages = _messageService.GetUserMessages(userIdInt)
            };

            return View(model);
        }

        // GET: Account/UpdateProfile
        [HttpGet]
        public async Task<IActionResult> UpdateProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userRole = roles.FirstOrDefault() ?? "Customer";

            var model = new UserProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Role = userRole
            };

            return View(model);
        }

        // POST: Account/UpdateProfile
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(UserProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // POST: Account/DeleteAccount
        [HttpPost]
        public async Task<IActionResult> DeleteAccount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                TempData["ErrorMessage"] = "Administrators cannot delete their own accounts from here.";
                return RedirectToAction("Index");
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                await _signInManager.SignOutAsync();
                TempData["SuccessMessage"] = "Your account has been deleted successfully.";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return RedirectToAction("Index");
        }

        // GET: Account/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var removePasswordResult = await _userManager.RemovePasswordAsync(user);
            if (!removePasswordResult.Succeeded)
            {
                foreach (var error in removePasswordResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            var addPasswordResult = await _userManager.AddPasswordAsync(user, model.NewPassword);
            if (addPasswordResult.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Password changed successfully!";
                return RedirectToAction("Index");
            }

            foreach (var error in addPasswordResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            bool success = _reservationService.CancelUserReservation(id, user.Id);
            if (success)
            {
                TempData["SuccessMessage"] = "Reservation cancelled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to cancel this reservation.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Reorder(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            bool success = _reservationService.ReorderReservation(id, user.Id);
            if (success)
            {
                TempData["SuccessMessage"] = "New reservation requested successfully based on your past order!";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to reorder this reservation.";
            }

            return RedirectToAction("Index");
        }

        // GET: Account/EditReview/5
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditReview(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var review = _reviewService.GetOwnReview(id, user.Id);
            if (review == null)
            {
                TempData["ErrorMessage"] = "Review not found.";
                return RedirectToAction("Index");
            }

            return View(review);
        }

        // POST: Account/EditReview/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditReview(Review model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            ModelState.Remove(nameof(model.CustomerName));
            ModelState.Remove(nameof(model.ReviewDate));
            ModelState.Remove(nameof(model.IsApproved));
            ModelState.Remove(nameof(model.User));

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = _reviewService.UpdateOwnReview(model, user.Id);
            if (success)
            {
                TempData["SuccessMessage"] = "Your review was updated and is pending re-approval.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to update this review.";
            }

            return RedirectToAction("Index");
        }

        // POST: Account/DeleteReview/5
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            bool success = _reviewService.RemoveOwnReview(id, user.Id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? "Review deleted successfully."
                : "Unable to delete this review.";

            return RedirectToAction("Index");
        }

        // GET: Account/EditMessage/5
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var message = _messageService.GetOwnMessage(id, user.Id);
            if (message == null)
            {
                TempData["ErrorMessage"] = "Message not found.";
                return RedirectToAction("Index");
            }

            return View(message);
        }

        // POST: Account/EditMessage/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMessage(Message model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            ModelState.Remove(nameof(model.SenderName));
            ModelState.Remove(nameof(model.SenderEmail));
            ModelState.Remove(nameof(model.SentAt));
            ModelState.Remove(nameof(model.IsRead));
            ModelState.Remove(nameof(model.IsReplied));
            ModelState.Remove(nameof(model.User));

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = _messageService.UpdateOwnMessage(model, user.Id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? "Your message was updated successfully."
                : "Unable to update this message.";

            return RedirectToAction("Index");
        }

        // POST: Account/DeleteMessage/5
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            bool success = _messageService.RemoveOwnMessage(id, user.Id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? "Message deleted successfully."
                : "Unable to delete this message.";

            return RedirectToAction("Index");
        }

        // GET: Account/EditReservation/5
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditReservation(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var reservation = _reservationService.GetReservationForEdit(id, user.Id);
            if (reservation == null)
            {
                TempData["ErrorMessage"] = "Reservation not found or cannot be edited.";
                return RedirectToAction("Index");
            }

            var model = new EditReservationViewModel
            {
                Id = reservation.Id,
                ReservationDate = reservation.ReservationDate,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime,
                GuestCount = reservation.GuestCount
            };

            return View(model);
        }

        // POST: Account/EditReservation/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditReservation(EditReservationViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = _reservationService.UpdateReservation(model, user.Id);
            if (success)
            {
                TempData["SuccessMessage"] = "Reservation updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to update this reservation.";
            }

            return RedirectToAction("Index");
        }
    }
}