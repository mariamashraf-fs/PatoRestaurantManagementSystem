using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.ReservationServices;

namespace PatoRestuarant.Controllers
{
    public class AdminReservationsController : Controller
    {
        private readonly IReservationService _reservationService;

        public AdminReservationsController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public IActionResult Index()
        {
            var reservations = _reservationService.GetAllReservations();
            return View(reservations);
        }

        public IActionResult ChangeStatus(int id, ReservationStatus status)
        {
            var res = _reservationService.GetReservation(id);
            if (res == null) return NotFound();

            if (status == ReservationStatus.Confirmed)
            {
                var model = _reservationService.GetAvailableTables(res);
                return View(model);
            }
            else
            {
                _reservationService.ChangeStatus(res, status);
            }

            TempData["SuccessMessage"] = $"Reservation #{id} status changed to {status}.";
            return RedirectToAction("Index");
        }

        public IActionResult Confirm(ConfirmReservationViewModel model)
        {
            var res = _reservationService.GetReservation(model.Reservation.Id);
            if (res == null) return NotFound();

            res.Status = ReservationStatus.Confirmed;
            res.TableId = model.selectedTable;
            _reservationService.EditReservation(res);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _reservationService.RemoveReservation(id);
            TempData["SuccessMessage"] = "Reservation deleted successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var reservation = _reservationService.GetReservation(id);
            if (reservation == null) return NotFound();

            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Reservation reservation)
        {
            if (id != reservation.Id) return NotFound();

            if (!ModelState.IsValid) return View(reservation);

            _reservationService.EditReservation(reservation);
            TempData["SuccessMessage"] = "Reservation updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}