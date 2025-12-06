using Microsoft.AspNetCore.Mvc;

namespace COREMVC_SESSION_LOG_INMEMORYDB.Controllers
{
    public class SessionController : Controller
    {
        [HttpPost]
        [Route("_session/refresh")]
        public IActionResult Refresh()
        {
            // this touch keeps the session alive; also update sessionExpiry cookie
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return Unauthorized();

            var expiry = DateTime.UtcNow.AddMinutes(20);
            Response.Cookies.Append("sessionExpiry", expiry.ToString("o"), new CookieOptions
            {
                HttpOnly = false,
                IsEssential = true,
                Expires = expiry
            });

            return Ok();
        }
    }
}
