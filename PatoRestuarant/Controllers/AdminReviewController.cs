using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.ReviewServices;

namespace PatoRestuarant.Controllers
{
    //M2
    [Route("admin/reviews")]
    public class AdminReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public AdminReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var viewModel = _reviewService.GetDashboard();
            return View(viewModel);
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var review = _reviewService.GetReview(id);
            if (review == null) return View("NotFound");
            return View(review);
        }

        [HttpPost("toggle-approval/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleApproval(int id)
        {
            _reviewService.ToggleApproval(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var review = _reviewService.GetReview(id);
            if (review == null) return View("NotFound");
            return View(review);
        }

        [HttpPost("delete/{id}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            _reviewService.RemoveReview(id);
            return RedirectToAction(nameof(Index));
        }
    }

}