using Microsoft.EntityFrameworkCore;
using PraticeDay13_Update.Models;
namespace PraticeDay13_Update.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<EMP> EMPs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EMP>()
                .Property(e => e.Salary)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<EMP>()
                .Property(e => e.Name)
                .IsRequired();

            modelBuilder.Entity<EMP>()
                .Property(e => e.Department)
                .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}
