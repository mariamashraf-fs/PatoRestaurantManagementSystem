using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Repositories.CategoryRepository;
using PatoRestuarant.Services.CategoryServices;

namespace PatoRestuarant.Controllers
{

    public class AdminCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public AdminCategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Route("admin/category")]
        public IActionResult Index()
        {
            var categories = _categoryService.GetAllCategories();
            return View(categories);
        }

        [HttpGet]
        [Route("admin/category/create")]
        public IActionResult Create()
        {
            return View(new Category());
        }

        [HttpPost]
        [Route("admin/category/create")]
        public IActionResult Create(Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _categoryService.CreateCategory(category);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("admin/category/details/{id}")]
        public IActionResult Details(int id)
        {
            var category = _categoryService.GetCategory(id);
            if (category == null) return View("NotFound");
            return View(category);
        }

        [HttpGet]
        [Route("admin/category/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var category = _categoryService.GetCategory(id);
            if (category == null) return View("NotFound");
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("admin/category/edit/{id?}")]
        public IActionResult Edit(Category model)
        {
            ModelState.Remove("MenuItems");

            if (!ModelState.IsValid)
                return View(model);

            _categoryService.EditCategory(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Route("admin/category/delete/{id}")]
        public IActionResult Delete(int id)
        {
            var category = _categoryService.GetCategory(id);
            if (category == null) return View("NotFound");
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("admin/category/delete/{id}")]
        public IActionResult DeleteConfirmed(int id)
        {
            _categoryService.RemoveCategory(id);
            return RedirectToAction(nameof(Index));
        }
    }

}