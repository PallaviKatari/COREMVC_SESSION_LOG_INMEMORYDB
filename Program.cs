using COREMVC_SESSION_LOG_INMEMORYDB.Data;
using COREMVC_SESSION_LOG_INMEMORYDB.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services
builder.Services.AddControllersWithViews();

// In-memory EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("InMemDb");
});

// Session
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);           // Default session idle timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Seed DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

// Middlewares
app.UseStaticFiles();

// Request logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Session BEFORE auth middleware so auth can read session
app.UseSession();

// Auth middleware to protect routes
app.UseMiddleware<AuthMiddleware>();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Dashboard}/{id?}");

app.Run();

//In - memory EF Core DB (seeded user(s))

//Simple Login + Logout using Session (stores UserId, UserName, Role)

//Remember Me (persistent cookie that can rehydrate session)

//Role-based protection (admin vs user) with a small example

//Global Auth middleware that protects routes (except /Auth/* and static files)

//Request logging middleware that logs requests/responses to console

//Validation on login (DataAnnotations + ModelState)

//SweetAlert2 for login error, logout confirmation, and login success toast

//Font Awesome icons for Edit/Delete and logout button (dashboard)

//Session timeout warning (client-side SweetAlert warning when session is about to expire)

//JS that refreshes the session expiry cookie on each request via middleware (so warning stays accurate)