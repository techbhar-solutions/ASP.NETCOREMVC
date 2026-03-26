using Microsoft.AspNetCore.Mvc;

namespace PracticsProjects.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
