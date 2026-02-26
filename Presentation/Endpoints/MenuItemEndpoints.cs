using Microsoft.AspNetCore.Authorization;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Interfaces.IApplication;

namespace YoutubersChai.Api.Presentation.Endpoints
{
    public static class MenuItemEndpoints
    {
        public static void MapMenuItemEndpoints(this WebApplication app)
        {
            app.MapGet("/api/menuitems", async (IMenuItemService service) =>
            {
                var items = await service.GetAllMenuItems();
                return Results.Ok(items);
            })
                .RequireAuthorization()
                .WithTags("MenuItems");

            app.MapGet("/api/menuitems/{id}", async (int id, IMenuItemService service) =>
            {
                var item = await service.GetMenuItemById(id);
                return item is not null ? Results.Ok(item) : Results.NotFound();
            })
                .RequireAuthorization()
                .WithTags("MenuItems");

            app.MapPost("/api/menuitems", async (
                MenuItem menuItem,
                IMenuItemService service) =>
            {
                var (createdItem, errors) = await service.AddMenuItem(menuItem);
                if( errors is not null )
                    return Results.ValidationProblem(errors);

                if (createdItem is null)
                    return Results.Problem("Some problem occured while adding the MenuItem.");

                return Results.Created($"/api/menuitems/{createdItem.Id}", createdItem);
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("MenuItems");

            app.MapPut("/api/menuitems/{id}", async (
                int id,
                MenuItem updatedItem,
                IMenuItemService service) =>
            {
                var (success, errors) = await service.UpdateMenuItemById(id, updatedItem);
                if( errors is not null )
                    return Results.ValidationProblem(errors);

                return success ? Results.NoContent() : Results.NotFound();
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("MenuItems");

            app.MapDelete("/api/menuitems/{id}", async (int id, IMenuItemService service) =>
            {
                var success = await service.DeleteMenuItemById(id);
                return success ? Results.NoContent() : Results.NotFound();
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("MenuItems");
        }
    }
}