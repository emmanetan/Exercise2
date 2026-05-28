using Microsoft.AspNetCore.Mvc;

namespace Movies.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
