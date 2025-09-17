using Microsoft.AspNetCore.Mvc;

namespace Day04Lab.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
