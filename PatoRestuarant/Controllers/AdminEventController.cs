using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Context;
using PatoRestuarant.Models;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.EvantServices;
using System.Reflection.Metadata;

namespace PatoRestuarant.Controllers
{
    public class AdminEventController : Controller
    {
        private readonly IEventService _eventService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminEventController(IEventService eventService, IWebHostEnvironment webHostEnvironment)
        {
            _eventService = eventService;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var events = _eventService.GetAllEvents();
            var viewModel = new AdminEventViewModel
            {
                Events = events.ToList(),
                TotalEvents = events.Count(),
                UpcomingEvents = events.Count(e => e.EventDate >= DateTime.Now),
                PastEvents = events.Count(e => e.EventDate < DateTime.Now)
            };
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create() => View(new Event());

        [HttpPost]
        public IActionResult Create(Event ev, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(ev);

            if (imageFile != null)
            {
                string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "event");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                ev.ImageUrl = "/images/event/" + fileName;
            }

            _eventService.CreateEvent(ev);
            TempData["SuccessMessage"] = "Event created successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _eventService.RemoveEvent(id);
            TempData["SuccessMessage"] = "Event deleted successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ev = _eventService.GetEvent(id);
            if (ev == null) return RedirectToAction("Index");
            return View(ev);
        }

        [HttpPost]
        public IActionResult Edit(int id, Event ev, IFormFile? imageFile)
        {
            if (id != ev.Id) return NotFound();
            if (!ModelState.IsValid) return View(ev);

            if (imageFile != null)
            {
                string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "event");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                ev.ImageUrl = "/images/event/" + fileName;
            }

            _eventService.EditEvent(ev);
            TempData["SuccessMessage"] = "Event updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Detials(int id)
        {
            var ev = _eventService.GetEvent(id);
            if (ev == null) return RedirectToAction("Index");
            return View(ev);
        }

        public IActionResult ToggleStatus(int id)
        {
            _eventService.ToggleStatus(id);
            TempData["SuccessMessage"] = "Event status toggled successfully!";
            return RedirectToAction("Index");
        }
    }
}
