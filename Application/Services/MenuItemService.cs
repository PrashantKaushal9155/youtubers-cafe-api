using FluentValidation;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IApplication;
using YoutubersChai.Api.Domain.Interfaces.IRepository;

namespace YoutubersChai.Api.Application.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository menuItemRepository;
        private readonly IValidator<MenuItem> validator;
        public MenuItemService (IMenuItemRepository menuItemRepository, IValidator<MenuItem> validator)
        {
            this.menuItemRepository = menuItemRepository;
            this.validator = validator;
        }
        public async Task<IEnumerable<MenuItem>> GetAllMenuItems()
        {
            return await menuItemRepository.GetAllMenuItems();
        }

        public async Task<MenuItem?> GetMenuItemById(int id)
        {
            return await menuItemRepository.GetMenuItemById(id);
        }

        public async Task<(MenuItem? item, Dictionary<string, string[]>? errors)> AddMenuItem(MenuItem menuItem)
        {
            var validationResult = await validator.ValidateAsync(menuItem);
            if (!validationResult.IsValid)
            {
                var errorDict = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                return (null, errorDict);
            }

            var created = await menuItemRepository.AddMenuItem(menuItem);
            return (created, null);
        }

        public async Task<(bool success, Dictionary<string, string[]>? errors)> UpdateMenuItemById(int id, MenuItem updatedMenuItem)
        {
            var validationResult = await validator.ValidateAsync(updatedMenuItem);
            if(!validationResult.IsValid)
            {
                var errorDict = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                return (false, errorDict);
            }
            var existing = await menuItemRepository.GetMenuItemById(id);
            if (existing == null)
                return (false, null);

            existing.Name = updatedMenuItem.Name;
            existing.Price = updatedMenuItem.Price;
            existing.CategoryId = updatedMenuItem.CategoryId;

            var updated = await menuItemRepository.UpdateMenuItemById(existing);
            return (updated, null);
        }

        public async Task<bool> DeleteMenuItemById(int id)
        {
            var menuItem = await menuItemRepository.GetMenuItemById(id);
            if(menuItem == null)
                return false;
            return await menuItemRepository.DeleteMenuItemById(menuItem);
        }
    }
}
