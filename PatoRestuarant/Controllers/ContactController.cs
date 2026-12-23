using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Models;
using PatoRestuarant.Services;
using PatoRestuarant.Services.MessageServices;

namespace PatoRestuarant.Controllers
{

    public class ContactController : Controller
    {
        private readonly IMessageService _messageService;
        private readonly UserManager<User> _userManager;

        public ContactController(IMessageService messageService, UserManager<User> userManager)
        {
            _messageService = messageService;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(Message message)
        {
            ModelState.Remove(nameof(message.SentAt));
            ModelState.Remove(nameof(message.IsRead));
            ModelState.Remove(nameof(message.IsReplied));

            if (ModelState.IsValid)
            {
                if (User.Identity != null && User.Identity.IsAuthenticated)
                {
                    var currentUser = _userManager.GetUserAsync(User).Result;
                    if (currentUser != null)
                    {
                        message.UserId = currentUser.Id;
                    }
                }

                message.SentAt = DateTime.Now;
                message.IsRead = false;
                message.IsReplied = false;

                _messageService.AddMessage(message);

                return RedirectToAction(nameof(Index));
            }

            return View("Index", message);
        }
    }
}