using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Domain.Interfaces.IRepository
{
    public interface IMenuItemRepository
    {
        Task<IEnumerable<MenuItem>> GetAllMenuItems();
        Task<MenuItem?> GetMenuItemById(int id);
        Task<MenuItem> AddMenuItem(MenuItem menuItem);
        Task<bool> UpdateMenuItemById(MenuItem menuItem);
        Task<bool> DeleteMenuItemById(MenuItem menuItem);
    }
}
