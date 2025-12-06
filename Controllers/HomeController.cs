using System.Diagnostics;
using COREMVC_SESSION_LOG_INMEMORYDB.Models;
using Microsoft.AspNetCore.Mvc;

namespace COREMVC_SESSION_LOG_INMEMORYDB.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            // AuthMiddleware already ensures session exists
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.FullName = HttpContext.Session.GetString("FullName");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            return View();
        }
    }
}
