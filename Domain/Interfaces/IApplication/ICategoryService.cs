using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Domain.Interfaces.IApplication
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category?> GetCategoryById(int id);
        Task<(Category? newCategory, Dictionary<string, string[]>? errors)> AddCategory(Category category);
        Task<(bool success, Dictionary<string, string[]>? errors)> UpdateCategoryById(int id, Category category);
        Task<bool> DeleteCategoryById(int id);
    }
}
