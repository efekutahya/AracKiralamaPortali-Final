using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaPortaliMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()   => View();
        public IActionResult About()   => View();
        public IActionResult Contact() => View();
    }
}
