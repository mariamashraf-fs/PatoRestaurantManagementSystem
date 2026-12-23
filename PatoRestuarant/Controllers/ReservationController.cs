using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Models;
using PatoRestuarant.Services.ReservationServices;

namespace PatoRestuarant.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly UserManager<User> _userManager;

        public ReservationController(IReservationService reservationService, UserManager<User> userManager)
        {
            _reservationService = reservationService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [Authorize] 
        public async Task<IActionResult> Index(Reservation reservation)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Please correct the errors below and try submitting again";
                return View(reservation);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null)
            {
                reservation.UserId = currentUser.Id;
            }

            reservation.CreatedAt = DateTime.Now;
            reservation.Status = ReservationStatus.Pending;

            _reservationService.AddReservation(reservation);

            TempData["SuccessMessage"] = "Your table reservation request was submitted successfully!";
            return RedirectToAction("Index", "Account");
        }
    }
}