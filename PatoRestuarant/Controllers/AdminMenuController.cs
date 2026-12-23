using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Services.MenuServices;

public class AdminMenuController : Controller
{
    private readonly IMenuService _menuService;

    public AdminMenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [Route("admin/menu")]
    public IActionResult Index()
    {
        var menuItems = _menuService.GetAllMenus();
        return View(menuItems);
    }

    [HttpGet]
    [Route("admin/menu/create")]
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_menuService.GetCategiries(), "Id", "Name");
        return View(new MenuItem());
    }

    [HttpPost]
    [Route("admin/menu/create")]
    public IActionResult Create(MenuItem menuItem, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
            return View(menuItem);

        if (imageFile != null)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/menu", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            menuItem.ImageUrl = "/images/menu/" + fileName;
        }

        _menuService.CreateMenu(menuItem);
        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("admin/menu/edit/{id}")]
    public IActionResult Edit(int id)
    {
        var product = _menuService.GetMenu(id);
        if (product == null) return View("NotFound");

        ViewBag.Categories = new SelectList(_menuService.GetCategiries(), "Id", "Name", product.CategoryId);
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("admin/menu/edit/{id?}")]
    public IActionResult Edit(MenuItem model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(_menuService.GetCategiries(), "Id", "Name", model.CategoryId);
            return View(model);
        }

        var product = _menuService.GetMenu(model.Id);
        if (product == null) return View("NotFound");

        product.Name = model.Name;
        product.Price = model.Price;
        product.Description = model.Description;
        product.CategoryId = model.CategoryId;
        product.IsAvailable = model.IsAvailable;
        product.IsSpecial = model.IsSpecial;

        if (imageFile != null)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/menu", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            product.ImageUrl = "/images/menu/" + fileName;
        }
        else
        {
            // هنا بنحافظ على الصورة القديمة
            product.ImageUrl = product.ImageUrl;
        }

        _menuService.EditMenu(product);
        return RedirectToAction("Index");
    }


    [HttpGet]
    [Route("admin/menu/delete/{id}")]
    public IActionResult Delete(int id)
    {
        var product = _menuService.GetMenu(id);
        if (product == null) return View("NotFound");
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("admin/menu/delete/{id}")]
    public IActionResult DeleteConfirmed(int id)
    {
        _menuService.RemoveMenu(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Route("admin/menu/details/{id}")]
    public IActionResult Details(int id)
    {
        var product = _menuService.GetMenu(id);
        if (product == null) return View("NotFound");
        return View(product);
    }
}
