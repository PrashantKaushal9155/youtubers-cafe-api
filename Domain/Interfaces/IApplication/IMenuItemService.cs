using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Domain.Interfaces.IApplication
{
    public interface IMenuItemService
    {
        Task<IEnumerable<MenuItem>> GetAllMenuItems();
        Task<MenuItem?> GetMenuItemById(int id);
        Task<(MenuItem? item, Dictionary<string, string[]>? errors)> AddMenuItem(MenuItem menuItem);
        Task<(bool success, Dictionary<string, string[]>? errors)> UpdateMenuItemById(int id, MenuItem menuItem);
        Task<bool> DeleteMenuItemById(int id);
    }
}
