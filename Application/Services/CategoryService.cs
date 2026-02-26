using FluentValidation;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IApplication;
using YoutubersChai.Api.Domain.Interfaces.IRepository;

namespace YoutubersChai.Api.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository repository;
        private readonly IValidator<Category> validator;

        public CategoryService(ICategoryRepository repository, IValidator<Category> validator)
        {
            this.repository = repository;
            this.validator = validator;
        }

        public Task<IEnumerable<Category>> GetAllCategories()
        {
            return repository.GetAllCategories();
        }

        public Task<Category?> GetCategoryById(int id)
        {
            return repository.GetCategoryById(id);
        }

        public async Task<(Category? newCategory, Dictionary<string, string[]>? errors)> AddCategory(Category category)
        {
            var validatioResult = await validator.ValidateAsync(category);

            if (!validatioResult.IsValid)
            {
                var errorDict = validatioResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                return (null, errorDict);
            }

            var created = await repository.AddCategory(category);
            return (created, null);
        }

        public async Task<(bool success, Dictionary<string, string[]>? errors)> UpdateCategoryById(int id, Category category)
        {
            var validationResult = await validator.ValidateAsync(category);
            if (!validationResult.IsValid)
            {
                var errorDict = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                return (false, errorDict);
            }

            var existing = await repository.GetCategoryById(id);
            if (existing is null)
                return (false, null);

            existing.Name = category.Name;

            var updated =await repository.UpdateCategoryById(category);
            return (updated, null);
        }

        public async Task<bool> DeleteCategoryById(int id)
        {
            var existing = await repository.GetCategoryById(id);
            if(existing is null)
                return false;

            return await repository.DeleteCategoryById(existing);
        }
    }
}
