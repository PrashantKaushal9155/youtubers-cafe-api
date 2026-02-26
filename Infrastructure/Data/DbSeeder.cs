using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Infrastructure.Data
{
    public class DbSeeder
    {
        private readonly AppDbContext context;
        private readonly IPasswordHasher<User> passwordHasher;

        public DbSeeder (AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            this.context = context;
            this.passwordHasher = passwordHasher;
        }

        public void SeedData()
        {
            context.Database.Migrate();

            SeedCategories();
            SeedMenuItems();
            SeedUsers();

            context.SaveChanges();
        }

        private void SeedCategories()
        {
            var defaultCategories = new List<string> { "Tea", "Coffee", "Pizza", "Sandwich", "Pasta" };
            foreach (var category in defaultCategories)
            {
                if(!context.Categories.Any(c => c.Name == category))
                {
                    context.Categories.Add(new Category { Name = category });
                }
                context.SaveChanges();
            }
        }

        private void SeedMenuItems()
        {
            var chaiCategory = context.Categories.FirstOrDefault(c => c.Name == "Tea");
            var pizzaCategory = context.Categories.FirstOrDefault(c => c.Name == "Pizza");

            if(chaiCategory != null)
            {
                AddMenuItemIfNotExists("Masala Chai", 25, chaiCategory.Id);
                AddMenuItemIfNotExists("Adrak Chai", 25, chaiCategory.Id);
            }

            if(pizzaCategory != null)
            {
                AddMenuItemIfNotExists("Margherita Pizza", 199, pizzaCategory.Id);
                AddMenuItemIfNotExists("Peppy Pizza", 269, pizzaCategory.Id);
            }
        }

        private void AddMenuItemIfNotExists(string name, decimal price, int categoryId)
        {
            if (!context.MenuItems.Any(m => m.Name == name && m.CategoryId == categoryId))
            {
                context.MenuItems.Add(new MenuItem
                {
                    Name = name,
                    Price = price,
                    CategoryId = categoryId 
                });
            }
        }

        private void SeedUsers()
        {
            if (!context.Users.Any(u => u.Username == "admin"))
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Role = "admin",
                };

                adminUser.Password = passwordHasher.HashPassword(adminUser, "Admin@123");

                context.Users.Add(adminUser);
            }
        }
    }
}
