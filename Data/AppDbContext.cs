using Microsoft.EntityFrameworkCore;
using WebAppBackend.Models;

namespace WebAppBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraint on Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Check constraint for Designation (SQL Server)
            modelBuilder.Entity<User>()
                .HasCheckConstraint("CK_User_Designation", "[Designation] IN ('Student', 'Teacher')");
        }
    }
}
