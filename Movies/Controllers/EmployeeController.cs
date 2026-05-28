using Microsoft.AspNetCore.Mvc;

namespace Movies.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
