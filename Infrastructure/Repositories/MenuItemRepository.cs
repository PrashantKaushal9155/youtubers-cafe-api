using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IRepository;
using YoutubersChai.Api.Infrastructure.Data;

namespace YoutubersChai.Api.Infrastructure.Repositories
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly AppDbContext context;
        public MenuItemRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<MenuItem>> GetAllMenuItems()
        {
            try
            {
                return await context.MenuItems
                    .Include(m => m.Category)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching all MenuItems", ex);
            }
        }

        public async Task<MenuItem?> GetMenuItemById(int id)
        {
            try
            {
                return await context.MenuItems
                    .Include(m => m.Category)
                    .FirstOrDefaultAsync(m => m.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching menuItem for the particular Id", ex);
            }
        }

        public async Task<MenuItem> AddMenuItem(MenuItem menuItem)
        {
            try
            {
                context.MenuItems.Add(menuItem);
                await context.SaveChangesAsync();
                return menuItem;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to add the menuItem.", ex);
            }
        }

        public async Task<bool> UpdateMenuItemById(MenuItem menuItem)
        {
            try
            {
                context.MenuItems.Update(menuItem);
                return await context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to Update the MenuItem.", ex);
            }
        }

        public async Task<bool> DeleteMenuItemById(MenuItem menuItem)
        {
            try
            {
                context.MenuItems.Remove(menuItem);
                return await context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete the MenuItem.", ex);
            }
        }
    }
}
