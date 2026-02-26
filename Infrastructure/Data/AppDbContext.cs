using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Specify precision and scale for Price
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasColumnType("decimal(18,2)");

            // Specify precision and scale for PriceAtTheTime
            modelBuilder.Entity<OrderItem>()
                .Property(m => m.PriceAtTheTime)
                .HasColumnType("decimal(18,2)");
        }
    }
}
