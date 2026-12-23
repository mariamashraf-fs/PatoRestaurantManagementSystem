using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.HomeServices;

namespace PatoRestuarant.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin")]
    public class AdminHomeController : Controller
    {
        private readonly IHomeService _homeService;

        public AdminHomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            var model = _homeService.GetDashboardData();
            return View(model);
        }
    }
}