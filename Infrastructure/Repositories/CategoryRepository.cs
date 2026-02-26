using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IRepository;
using YoutubersChai.Api.Infrastructure.Data;

namespace YoutubersChai.Api.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext context;

        public CategoryRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            try
            {
                return await context.Categories
                    .Include(c => c.MenuItems)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch all categories.", ex);
            }
        }

        public async Task<Category?> GetCategoryById(int id)
        {
            try
            {
                return await context.Categories
                    .Include(c => c.MenuItems)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to fetch the category.", ex);
            }
        }

        public async Task<Category> AddCategory(Category category)
        {
            try
            {
                context.Categories.Add(category);
                await context.SaveChangesAsync();
                return category;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to add the category", ex);
            }
        }

        public async Task<bool> UpdateCategoryById(Category category)
        {
            try
            {
                context.Categories.Update(category);
                return await context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update the category", ex);
            }
        }

        public async Task<bool> DeleteCategoryById(Category category)
        {
            try
            {
                context.Categories.Remove(category);
                return await context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete the category", ex);
            }
        }
    }
}
