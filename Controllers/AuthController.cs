using COREMVC_SESSION_LOG_INMEMORYDB.Data;
using COREMVC_SESSION_LOG_INMEMORYDB.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace COREMVC_SESSION_LOG_INMEMORYDB.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext db, ILogger<AuthController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginVM());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                // return view and show client-side SweetAlert from view if invalid
                return View(vm);
            }

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == vm.Username && u.Password == vm.Password);
            if (user == null)
            {
                ViewBag.LoginFailed = true; // view will show SweetAlert error
                return View(vm);
            }

            // Save in Session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Username);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("FullName", user.FullName);

            // Set session expiry cookie (used by client JS to show timeout warning)
            var expiry = DateTime.UtcNow.AddMinutes(20);
            Response.Cookies.Append("sessionExpiry", expiry.ToString("o"), new CookieOptions
            {
                HttpOnly = false,
                IsEssential = true,
                Expires = expiry
            });

            // Remember Me cookie (persistent)
            if (vm.RememberMe)
            {
                var rem = new
                {
                    UserId = user.Id,
                    Username = user.Username,
                    Expires = DateTime.UtcNow.AddDays(7)
                };
                var json = JsonSerializer.Serialize(rem);
                Response.Cookies.Append("RememberMe", json, new CookieOptions
                {
                    HttpOnly = true,
                    Expires = DateTime.UtcNow.AddDays(7),
                    IsEssential = true
                });
            }
            else
            {
                // Remove any existing RememberMe
                if (Request.Cookies.ContainsKey("RememberMe"))
                {
                    Response.Cookies.Delete("RememberMe");
                }
            }

            // On successful login tell view to show SweetAlert success toast
            TempData["LoginSuccess"] = "Welcome " + user.FullName;

            return RedirectToAction("Dashboard", "Home");
        }

        public IActionResult Logout()
        {
            // Clear session and cookies
            HttpContext.Session.Clear();

            if (Request.Cookies.ContainsKey("RememberMe"))
                Response.Cookies.Delete("RememberMe");

            if (Request.Cookies.ContainsKey("sessionExpiry"))
                Response.Cookies.Delete("sessionExpiry");

            return RedirectToAction("Login");
        }
    }
}
