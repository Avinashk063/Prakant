using Microsoft.AspNetCore.Mvc;
using Prakant.Models;

namespace Prakant.Controllers
{
    public class CompanyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult ManagementTeam()
        {
            return View();
        }
        public IActionResult Clients()
        {
            return View();
        }
        public IActionResult Exports()
        {
            return View();
        }
        public IActionResult Careers()
        {
            return View();
        }
    }
}
