// ============================================================
// FILE 2: Controllers/AccountController.cs
// ============================================================
using Microsoft.AspNetCore.Mvc;
using ProjectApplication.webapi.Services;

namespace ProjectApplication.webapi.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserToken") != null)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Email and password are required.";
                return View();
            }

            var result = await _authService.LoginAsync(email, password);

            if (result.Success)
            {
                HttpContext.Session.SetString("UserToken", result.Token);
                HttpContext.Session.SetString("UserEmail", email);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = result.Error ?? "Login failed. Please try again.";
            return View();
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}