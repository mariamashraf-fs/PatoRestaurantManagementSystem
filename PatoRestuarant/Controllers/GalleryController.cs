using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Models;
using PatoRestuarant.Services.BlogServices;
using PatoRestuarant.Services.EvantServices;
using PatoRestuarant.Services.MenuServices;
using PatoRestuarant.ViewModels;
using System.Linq;

public class GalleryController : Controller
{
    private readonly IBlogService blogService;
    private readonly IEventService eventService;
    private readonly IMenuService menuService;

    public GalleryController(IBlogService blogService, IEventService eventService, IMenuService menuService)
    {
        this.blogService = blogService;
        this.eventService = eventService;
        this.menuService = menuService;
    }

    public IActionResult Index(string category = "all", int page = 1)
    {
        int pageSize = 6;

        var blogs = blogService.GetAllBlogs().ToList();   
        var events = eventService.GetAllEvents().ToList(); 
        var menus = menuService.GetAllMenus().ToList();   

        int totalItems = blogs.Count + events.Count + menus.Count;
        int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

        var viewModel = new GalleryViewModel
        {
            Blogs = blogs.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            Events = events.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            MenuItems = menus.Skip((page - 1) * pageSize).Take(pageSize).ToList()
        };

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages > 0 ? totalPages : 1;

        return View(viewModel);
    }
}