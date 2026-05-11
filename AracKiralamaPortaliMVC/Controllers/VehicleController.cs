using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaPortaliMVC.Controllers
{

    public class VehicleController : Controller
    {
        public IActionResult Index()         => View();
        public IActionResult Details(int id) => View(model: id);
    }
}
