using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Services.StaffServices;
using System.Linq;

namespace PatoRestuarant.Controllers
{
    public class AboutController : Controller
    {
        private readonly IStaffService staffService;
        public AboutController(IStaffService staffService)
        {
            this.staffService = staffService;
        }

        public IActionResult Index()
        {
            var chef = staffService.GetAllStaff().Where(s => s.JobTitle[s.JobTitle.Length-1]=='f').ToList();
            return View(chef);
        }
    }
}
