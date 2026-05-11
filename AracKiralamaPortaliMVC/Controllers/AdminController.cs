using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaPortaliMVC.Controllers
{
    public class AdminController : Controller
    {

        private IActionResult Guard(Func<IActionResult> action)
        {
            var roles = HttpContext.Session.GetString("UserRoles") ?? "";
            return roles.Contains("Admin") ? action() : RedirectToAction("Login", "Account");
        }

        public IActionResult Dashboard()  => Guard(() => View());
        public IActionResult Vehicles()   => Guard(() => View());
        public IActionResult Categories() => Guard(() => View());
        public IActionResult Rentals()    => Guard(() => View());
        public IActionResult Locations()  => Guard(() => View());
        public IActionResult Users()      => Guard(() => View());
    }
}
