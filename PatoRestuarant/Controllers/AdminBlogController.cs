using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.BlogServices;
using System.IO;

namespace PatoRestuarant.Controllers
{
    public class AdminBlogController : Controller
    {
        private readonly IBlogService _blogService;

        public AdminBlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public IActionResult Index()
        {
            var blogs = _blogService.GetAllBlogs();
            var viewModel = new AdminBlogViewModel
            {
                Blogs = blogs.ToList(),
                TotalBlogs = blogs.Count(),
                PublishedBlogs = blogs.Count(b => b.IsPublished),
                UnpublishedBlogs = blogs.Count(b => !b.IsPublished)
            };
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create() => View(new Blog());

        [HttpPost]
        public IActionResult Create(Blog blog, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(blog);
            if (imageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/blog", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                blog.ImageUrl = "/images/blog/" + fileName;
            }
            _blogService.CreateBlog(blog);
            TempData["SuccessMessage"] = "Successful Create!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _blogService.RemoveBlog(id);
            TempData["SuccessMessage"] = "Successful Delete!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var blog = _blogService.GetBlog(id);
            if (blog == null) return RedirectToAction("Index");
            return View(blog);
        }

        [HttpPost]
        public IActionResult Edit(int id, Blog blog, IFormFile? imageFile)
        {
            if (id != blog.Id) return NotFound();
            if (!ModelState.IsValid) return View(blog);

            if (imageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/blog", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                blog.ImageUrl = "/images/blog/" + fileName;
            }
            _blogService.EditBlog(blog);
            TempData["SuccessMessage"] = "Successful Edit!";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Detials(int id)
        {
            var blog = _blogService.GetBlog(id);
            if (blog == null) return RedirectToAction("Index");
            return View(blog);
        }

        public IActionResult ToggleStatus(int id)
        {
            _blogService.ToggleStatus(id);
            return RedirectToAction("Index");
        }
    }

}
