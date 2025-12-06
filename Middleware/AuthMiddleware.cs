using COREMVC_SESSION_LOG_INMEMORYDB.Data;
using System.Text.Json;

namespace COREMVC_SESSION_LOG_INMEMORYDB.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string[] _excludedPaths = new[] { "/auth/login", "/auth/logout", "/css/", "/js/", "/lib/", "/favicon.ico" };

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, AppDbContext db)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // Allow static and auth paths
            if (_excludedPaths.Any(p => path.StartsWith(p))) { await _next(context); return; }

            // If session has user, refresh the session-expiry cookie
            var userId = context.Session.GetInt32("UserId");
            if (userId.HasValue)
            {
                // Update sessionExpiry cookie so client-side knows
                SetSessionExpiryCookie(context);
                await _next(context);
                return;
            }

            // If RememberMe cookie exists, try to rehydrate session
            if (context.Request.Cookies.TryGetValue("RememberMe", out var rememberVal))
            {
                try
                {
                    var rem = JsonSerializer.Deserialize<RememberMeCookie?>(rememberVal);
                    if (rem != null)
                    {
                        var user = db.Users.FirstOrDefault(u => u.Id == rem.UserId && u.Username == rem.Username);
                        if (user != null)
                        {
                            // Recreate session
                            context.Session.SetInt32("UserId", user.Id);
                            context.Session.SetString("UserName", user.Username);
                            context.Session.SetString("UserRole", user.Role);
                            context.Session.SetString("FullName", user.FullName);

                            SetSessionExpiryCookie(context);
                            await _next(context);
                            return;
                        }
                    }
                }
                catch { /* ignore malformed cookie */ }
            }

            // Not authenticated -> redirect to login
            context.Response.Redirect("/Auth/Login");
        }

        private void SetSessionExpiryCookie(HttpContext context)
        {
            // Determine server-side idle timeout (mirror Program.cs). We'll use 20 minutes here.
            var expiry = DateTime.UtcNow.AddMinutes(20);
            context.Response.Cookies.Append("sessionExpiry", expiry.ToString("o"), new CookieOptions
            {
                HttpOnly = false,
                IsEssential = true,
                Expires = expiry
            });
        }

        private class RememberMeCookie
        {
            public int UserId { get; set; }
            public string Username { get; set; } = "";
            public DateTime Expires { get; set; }
        }
    }
}
