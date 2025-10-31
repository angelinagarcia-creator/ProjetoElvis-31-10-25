using Microsoft.AspNetCore.Mvc;

namespace ProjetoDoElvis.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
