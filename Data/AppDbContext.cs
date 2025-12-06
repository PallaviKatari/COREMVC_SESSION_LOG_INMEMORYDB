using COREMVC_SESSION_LOG_INMEMORYDB.Models.YourApp.Models;
using Microsoft.EntityFrameworkCore;

namespace COREMVC_SESSION_LOG_INMEMORYDB.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<User> Users { get; set; } = null!;
    }
}
