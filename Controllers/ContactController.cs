using Microsoft.AspNetCore.Mvc;
using Prakant.Models;

namespace Prakant.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            // send email / save to DB here
            TempData["Success"] = "true";
            return RedirectToAction("Contact");
        }
        [HttpGet]
        public IActionResult Distributor()
        {
            return View();
        }

    }
}
