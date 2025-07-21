using FluentValidation;
using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Models;
using YoutubersChai.Api.Infrastructure.Data;

namespace Youtuber_sChai.Api.Endpoints
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this WebApplication app)
        {
            app.MapGet("/api/categories", async (AppDbContext db) =>
            {
                var categories = await db.Categories.Include(c => c.MenuItems).ToListAsync();
                return Results.Ok(categories);
            })
                .WithTags("Categories");

            app.MapGet("/api/categories/{id}", async (int id, AppDbContext db) =>
            {
                var category = await db.Categories.Include(c => c.MenuItems).FirstOrDefaultAsync();
                return category is not null ? Results.Ok(category) : Results.NotFound();
            })
                .WithTags("Categories");

            app.MapPost("/api/categories", async (
                Category category,
                IValidator<Category> validator,
                AppDbContext db) =>
            {
                var validationResult = await validator.ValidateAsync(category);
                if(!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
                db.Categories.Add(category);
                await db.SaveChangesAsync();
                return Results.Created($"/api/categories/{category.Id}", category);
            })
                .WithTags("Categories");

            app.MapPut("/api/categories/{id}", async (
                int id,
                Category updated,
                IValidator<Category> validator,
                AppDbContext db) =>
            {
                var validationResult = await validator.ValidateAsync(updated);
                if(!validationResult.IsValid)
                {
                    var error = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g =>  g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                        );
                    return Results.ValidationProblem(error);
                }
                var category = await db.Categories.FindAsync(id);
                if(category is null) return Results.NotFound();

                category.Name = updated.Name;
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
                .WithTags("Categories");

            app.MapDelete("/api/categories/{id}", async (int id, AppDbContext db) =>
            {
                var category = await db.Categories.FindAsync(id);
                if(category is null) return Results.NotFound();

                db.Categories.Remove(category);
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
                .WithTags("Categories");
        }
    }
}
