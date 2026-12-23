using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Services;
using PatoRestuarant.Services.BlogServices;

namespace PatoRestuarant.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogServices;

        public BlogController(IBlogService blogServices)
        {
            _blogServices = blogServices;
        }

        public IActionResult Index()
        {
            int page = 1;

            if (Request.Query.ContainsKey("page"))
            {
                if (int.TryParse(Request.Query["page"], out int parsedPage))
                {
                    page = parsedPage;
                }
            }

            int pageSize = 9;

            var allPublishedBlogs = _blogServices.GetAllBlogs()
                .Where(b => b.IsPublished)
                .OrderBy(b => b.Id) 
                .ToList();

            int totalBlogs = allPublishedBlogs.Count;

            var blogs = allPublishedBlogs
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalBlogs / (double)pageSize);

            return View(blogs);
        }

        public IActionResult Details(int id)
        {
            var blog = _blogServices.GetBlog(id);
            return View(blog);
        }
    }
}