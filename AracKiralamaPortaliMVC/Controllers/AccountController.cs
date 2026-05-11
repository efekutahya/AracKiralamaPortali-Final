using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaPortaliMVC.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("JwtToken") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("JwtToken") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }


        [HttpPost]
        public IActionResult SaveSession([FromBody] SessionSaveDto dto)
        {
            HttpContext.Session.SetString("JwtToken",  dto.Token);
            HttpContext.Session.SetString("UserEmail", dto.Email);
            HttpContext.Session.SetString("UserName",  dto.FullName);
            HttpContext.Session.SetString("UserRoles", string.Join(",", dto.Roles));
            return Ok();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("JwtToken") == null)
                return RedirectToAction("Login");
            return View();
        }

        public IActionResult AccessDenied() => View();
    }

    public class SessionSaveDto
    {
        public string       Token    { get; set; } = "";
        public string       Email    { get; set; } = "";
        public string       FullName { get; set; } = "";
        public List<string> Roles    { get; set; } = new();
    }
}
