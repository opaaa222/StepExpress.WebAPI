using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Models.Entities;

namespace StepExpress.Infrastructure.Data
{
    public class StepExpressDbContext : DbContext
    {
        public StepExpressDbContext(DbContextOptions<StepExpressDbContext> options)
            : base(options) { }

        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Email).HasMaxLength(256);
                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<Route>()
                .HasOne(r => r.Driver)
                .WithMany(d => d.Routes)
                .HasForeignKey(r => r.DriverId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}