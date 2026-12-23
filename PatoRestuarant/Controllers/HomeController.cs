using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.BlogServices;
using PatoRestuarant.Services.EvantServices;
using PatoRestuarant.Services.ReviewServices;

namespace PatoRestuarant.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        //M2
        private readonly PatoDbContext context;
        private readonly IBlogService blogService;
        private readonly IEventService eventService;
        private readonly IReviewService reviewService;
        private readonly UserManager<User> _userManager;


        public HomeController(PatoDbContext context, ILogger<HomeController> logger , IBlogService blogService,
            IEventService evenService, IReviewService reviewService, UserManager<User> userManager)
        {
           _logger = logger;
           this.context = context;
           this.blogService = blogService;
           this.eventService = evenService;
           this.reviewService = reviewService;
           _userManager = userManager;
        }

        //M2
        public IActionResult Index()
        {
            ViewBag.CustomerReviews = context.Reviews
                                              .Where(r => r.IsApproved)
                                              .OrderByDescending(r => r.ReviewDate)
                                              .Take(6)
                                              .ToList();
            var Home = new HomeViewModel()
            {
                Blogs=blogService.GetAllBlogs().Where(b => b.IsPublished)
                                               .OrderByDescending(b => b.PublishedDate)
                                               .Take(3)
                                               .ToList(),
                //Blogs = blogService.GetAllBlogs().Where(b => b.Id == 2 || b.Id == 20 || b.Id == 22).ToList(),

                Events =eventService.GetAllEvents().Where(e=>e.EventDate >= DateTime.Now && e.IsActive).ToList(),
                Reviews= context.Reviews
                                .Where(r => r.IsApproved)
                                .OrderByDescending(r => r.ReviewDate)
                                .Take(6)
                                .ToList()
            };

            return View(Home);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //M2
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> LeaveReview(Review newReview)
        {
            ModelState.Remove(nameof(newReview.ReviewDate));
            ModelState.Remove(nameof(newReview.IsApproved));
            ModelState.Remove(nameof(newReview.User));

            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null)
                {
                    newReview.UserId = currentUser.Id;
                }

                newReview.ReviewDate = DateTime.Now;
                newReview.IsApproved = false;

                context.Reviews.Add(newReview);
                context.SaveChanges();

                TempData["ReviewSubmitted"] = "Thank you! Your review has been submitted for moderation.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ReviewError"] = "Please fill out all fields correctly.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Event(int id)
        {
            var myEvent = eventService.GetEvent(id);
            return View(myEvent);
        }
    }
}