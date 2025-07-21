using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Domain.Models;
using YoutubersChai.Api.Infrastructure.Data;

namespace YoutubersChai.Api.Endpoints
{
    public static class MenuItemEndpoints
    {
        public static void MapMenuItemEndpoints(this WebApplication app)
        {
            app.MapGet("/api/menuitems", async (AppDbContext db) =>
            {
                var items = await db.MenuItems.Include(m => m.Category).ToListAsync();
                return Results.Ok(items);
            })
                .WithTags("MenuItems");

            app.MapGet("/api/menuitems/{id}", async (int id, AppDbContext db) =>
            {
                var item = await db.MenuItems.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id);
                return item is not null ? Results.Ok(item) : Results.NotFound();
            })
                .WithTags("MenuItems");

            app.MapPost("/api/menuitems", async (
                MenuItem menuItem,
                IValidator<MenuItem> validator,
                AppDbContext db) =>
            {
                var validationResult = await validator.ValidateAsync(menuItem);
                if(!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
                db.MenuItems.Add(menuItem);
                await db.SaveChangesAsync();
                return Results.Created($"/api/menuitems/{menuItem.Id}", menuItem);
            })
                .WithTags("MenuItems");

            app.MapPut("/api/menuitems/{id}", async (
                int id,
                MenuItem updatedItem,
                IValidator<MenuItem> validator,
                AppDbContext db) =>
            {
                var validationResult = await validator.ValidateAsync(updatedItem);
                if(!validationResult.IsValid)
                {
                    var errors = validationResult.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                        );
                    return Results.ValidationProblem(errors);
                }
                var existing = await db.MenuItems.FindAsync(id);
                if (existing is null) return Results.NotFound();

                existing.Name = updatedItem.Name;
                existing.Price = updatedItem.Price;
                existing.CategoryId = updatedItem.CategoryId;

                await db.SaveChangesAsync();
                return Results.NoContent();
            })
                .WithTags("MenuItems");

            app.MapDelete("/api/menuitems/{id}", async(int id, AppDbContext db) =>
            {
                var existing = db.MenuItems.Find(id);
                if (existing is null) return Results.NotFound();

                db.MenuItems.Remove(existing);
                await db.SaveChangesAsync();
                return Results.NoContent();
            })
                .WithTags("MenuItems");
        }
    }
}