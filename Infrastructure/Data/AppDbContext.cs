using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Models;

namespace YoutubersChai.Api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
            public DbSet<MenuItem> MenuItems { get; set; }
            public DbSet<Category> Categories { get; set; }
    }
}
