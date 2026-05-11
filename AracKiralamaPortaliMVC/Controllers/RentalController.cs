using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaPortaliMVC.Controllers
{
    public class RentalController : Controller
    {
        public IActionResult MyRentals()
        {
            if (HttpContext.Session.GetString("JwtToken") == null)
                return RedirectToAction("Login", "Account");
            return View();
        }

        public IActionResult Create(int vehicleId)
        {
            if (HttpContext.Session.GetString("JwtToken") == null)
                return RedirectToAction("Login", "Account");
            return View(model: vehicleId);
        }
    }
}
