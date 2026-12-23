using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.StaffServices;

namespace PatoRestuarant.Controllers
{
    [Route("admin/staff")]
    public class AdminStaffController : Controller
    {
        private readonly IStaffService _staffService;

        public AdminStaffController(IStaffService staffService)
        {
            _staffService = staffService;
        }

        [HttpGet("")]
        public IActionResult Index(string? search, string? shift)
        {
            var staffList = _staffService.GetAllStaff(search, shift);

            var viewModel = new StaffDashboardViewModel
            {
                Staff = staffList.ToList(),
                TotalStaff = staffList.Count(),
                ActiveStaff = staffList.Count(e => e.IsActive),
                InactiveStaff = staffList.Count(e => !e.IsActive),
                TotalPayroll = staffList.Where(e => e.IsActive).Sum(e => e.Salary),
                MorningShiftCount = staffList.Count(e => e.Shift == "Morning"),
                EveningShiftCount = staffList.Count(e => e.Shift == "Evening"),
                NightShiftCount = staffList.Count(e => e.Shift == "Night"),
                SearchQuery = search,
                ShiftFilter = shift
            };

            return View(viewModel);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            var model = new StaffFormViewModel
            {
                IsEdit = false,
                HireDate = DateTime.Today,
                Shift = "Morning",
                IsActive = true
            };
            return View(model);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StaffFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.IsEdit = false;
                return View(model);
            }

            var employee = new Employee
            {
                FullName = model.FullName.Trim(),
                JobTitle = model.JobTitle.Trim(),
                Salary = model.Salary,
                HireDate = model.HireDate,
                Shift = model.Shift,
                IsActive = model.IsActive
            };

            _staffService.CreateStaff(employee);
            TempData["SuccessMessage"] = $"Staff member '{employee.FullName}' was added successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var employee = _staffService.GetStaff(id);
            if (employee == null) return NotFound();

            var model = new StaffFormViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                JobTitle = employee.JobTitle,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                Shift = employee.Shift,
                IsActive = employee.IsActive,
                IsEdit = true
            };

            return View(model);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, StaffFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                model.IsEdit = true;
                return View(model);
            }

            var employee = _staffService.GetStaff(id);
            if (employee == null) return NotFound();

            employee.FullName = model.FullName.Trim();
            employee.JobTitle = model.JobTitle.Trim();
            employee.Salary = model.Salary;
            employee.HireDate = model.HireDate;
            employee.Shift = model.Shift;
            employee.IsActive = model.IsActive;

            _staffService.EditStaff(employee);
            TempData["SuccessMessage"] = $"Staff member '{employee.FullName}' was updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("toggle-status/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            _staffService.ToggleStatus(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _staffService.RemoveStaff(id);
            TempData["SuccessMessage"] = "Staff member was removed successfully!";
            return RedirectToAction(nameof(Index));
        }
    }

}
