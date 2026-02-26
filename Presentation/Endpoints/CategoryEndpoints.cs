using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IApplication;
using YoutubersChai.Api.Infrastructure.Data;

namespace YoutubersChai.Api.Presentation.Endpoints
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this WebApplication app)
        {
            app.MapGet("/api/categories", async (ICategoryService service) =>
            {
                var categories = await service.GetAllCategories();
                return Results.Ok(categories);
            })
                .RequireAuthorization()
                .WithTags("Categories");

            app.MapGet("/api/categories/{id}", async (int id, ICategoryService service) =>
            {
                var category = await service.GetCategoryById(id);
                return category is not null ? Results.Ok(category) : Results.NotFound();
            })
                .RequireAuthorization()
                .WithTags("Categories");

            app.MapPost("/api/categories", async (
                Category category,
                ICategoryService service) =>
            {
                var (createdCategory, errors) = await service.AddCategory(category);

                if (errors is not null)
                    return Results.ValidationProblem(errors);
                if (createdCategory is null)
                    return Results.Problem("Error while adding the category.");

                return Results.Created($"/api/categories/{category.Id}", category);
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("Categories");

            app.MapPut("/api/categories/{id}", async (
                int id,
                Category category,
                ICategoryService service) =>
            {
                var (success, errors) = await service.UpdateCategoryById(id, category);
                
                if (errors is not null)
                    return Results.ValidationProblem(errors);

                return success ? Results.NoContent() : Results.NotFound();
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("Categories");

            app.MapDelete("/api/categories/{id}", async (int id, ICategoryService service) =>
            {
                var success = await service.DeleteCategoryById(id);
                return success ? Results.NoContent() : Results.NotFound();
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("Categories");
        }
    }
}
