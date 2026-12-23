using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.UserServices;

namespace PatoRestuarant.Controllers
{
    [Route("admin/users")]
    public class AdminUsersController : Controller
    {
        private readonly IUserService _userService;

        public AdminUsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("")]
        public IActionResult Index(string? search, string? role)
        {
            var viewModel = _userService.GetDashboard(search, role);
            return View(viewModel);
        }

        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var user = _userService.GetUser(id);
            if (user == null) return NotFound();

            var model = new UserFormViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Role = user.Role,
                IsEdit = true
            };

            return View(model);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UserFormViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                model.IsEdit = true;
                return View(model);
            }

            var user = _userService.GetUser(id);
            if (user == null) return NotFound();

            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim().ToLower();
            user.PhoneNumber = model.PhoneNumber?.Trim() ?? string.Empty;
            user.Role = model.Role;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                user.PasswordHash = model.Password;
            }

            _userService.EditUser(user);
            TempData["SuccessMessage"] = $"User '{user.FullName}' was updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var user = _userService.GetUser(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _userService.RemoveUser(id);
            TempData["SuccessMessage"] = "User was removed successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}