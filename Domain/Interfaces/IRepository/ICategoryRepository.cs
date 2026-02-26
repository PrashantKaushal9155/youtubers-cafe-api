using YoutubersChai.Api.Domain.Entities;

namespace YoutubersChai.Api.Domain.Interfaces.IRepository
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category?> GetCategoryById(int id);
        Task<Category> AddCategory(Category category);
        Task<bool> UpdateCategoryById(Category category);
        Task<bool> DeleteCategoryById(Category category);
    }
}
