using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatoRestuarant.Context;
using PatoRestuarant.Models.ViewModels;
using PatoRestuarant.Services.MessageServices;

namespace PatoRestuarant.Controllers
{
   
    [Route("admin/messages")]
    public class AdminMessageController : Controller
    {
        private readonly IMessageService _messageService;

        public AdminMessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var messages = _messageService.GetAllMessages();
            var viewModel = new MessagesDashboardViewModel
            {
                Messages = messages.ToList(),
                TotalMessages = messages.Count(),
                PendingMessages = messages.Count(m => !m.IsRead),
                RepliedMessages = messages.Count(m => m.IsReplied)
            };
            return View(viewModel);
        }

        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var message = _messageService.GetMessage(id);
            if (message == null) return NotFound();

            _messageService.MarkAsRead(id);
            return View(message);
        }

        [HttpGet("reply/{id}")]
        public IActionResult Reply(int id)
        {
            var message = _messageService.GetMessage(id);
            if (message == null) return NotFound();

            _messageService.MarkAsReplied(id);

            var subject = Uri.EscapeDataString("Re: " + (message.Subject ?? ""));
            var gmailUrl = $"https://mail.google.com/mail/?view=cm&fs=1&to={message.SenderEmail}&su={subject}";
            return Redirect(gmailUrl);
        }

        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var message = _messageService.GetMessage(id);
            if (message == null) return View("NotFound");
            return View(message);
        }

        [HttpPost("delete/{id}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            _messageService.RemoveMessage(id);
            return RedirectToAction(nameof(Index));
        }
    }

}