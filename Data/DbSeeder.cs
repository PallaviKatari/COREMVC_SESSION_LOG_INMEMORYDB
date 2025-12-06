using COREMVC_SESSION_LOG_INMEMORYDB.Models.YourApp.Models;

namespace COREMVC_SESSION_LOG_INMEMORYDB.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext ctx)
        {
            if (ctx.Users.Any()) return;

            ctx.Users.AddRange(
                new User { Username = "admin", Password = "123", Role = "Admin", FullName = "Site Admin" },
                new User { Username = "alice", Password = "alicepwd", Role = "User", FullName = "Alice Example" }
            );

            ctx.SaveChanges();
        }
    }
}
