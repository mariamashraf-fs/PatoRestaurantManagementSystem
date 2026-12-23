using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Services.MenuServices;

namespace PatoRestuarant.Controllers
{
    public class MenuController : Controller
    {
        private readonly IMenuService menuService;

        public MenuController(IMenuService menuService)
        {
            this.menuService = menuService;
        }
        public IActionResult Index()
        {
            var menu = menuService.GetAllForMenu();
            return View(menu);
        }
        public IActionResult Details(int id)
        {
            var menuItem = menuService.GetMenu(id);
            return View(menuItem);
        }
    }
}
