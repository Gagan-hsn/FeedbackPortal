using Microsoft.AspNetCore.Mvc;
using FeedbackPortal.Models;

namespace FeedbackPortal.Controllers
{
    public class FeedbackController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(Feedback model)
        {
            if (!ModelState.IsValid) return View(model);
            ViewBag.Message = "Thank you for your feedback!";
            return View();
        }
    }
}
