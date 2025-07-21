using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Models;

namespace YoutubersChai.Api.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Run pending migrations automatically
            db.Database.Migrate();

            // Seed Categories if missing
            var defaultCategories = new List<string> { "Tea & Coffee", "Pizza", "Sandwich", "Pasta" };
            foreach (var categoryName in defaultCategories)
            {
                if(!db.Categories.Any(c => c.Name == categoryName))
                {
                    db.Categories.Add(new Category { Name = categoryName });
                }
            }
            db.SaveChanges();

            //Seed MenuItems if missing

                var chaiCategoryId = db.Categories.First(c => c.Name == "Tea & Coffee").Id;
                var pizzaCategoryId = db.Categories.First(c => c.Name == "Pizza").Id;

            var defaultMenuItems = new List<(string Name, decimal Price, int categoryId)>
                {
                    ("Masala Chai", 25, chaiCategoryId),
                    ("Cappuccino", 50, chaiCategoryId),
                    ("Margherita Pizza", 199, pizzaCategoryId),
                };
            foreach (var menuItem in defaultMenuItems)
            {
                if(!db.MenuItems.Any(m => m.Name == menuItem.Name && m.CategoryId == menuItem.categoryId))
                {
                    db.MenuItems.Add(new MenuItem
                    {
                        Name = menuItem.Name,
                        Price = menuItem.Price,
                        CategoryId = menuItem.categoryId
                    });
                }
            }
            db.SaveChanges();
        }
    }
}
