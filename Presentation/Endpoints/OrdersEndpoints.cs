using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using YoutubersChai.Api.Application.Dtos;
using YoutubersChai.Api.Domain.Entities;
using YoutubersChai.Api.Domain.Enums;
using YoutubersChai.Api.Infrastructure.Data;

namespace YoutubersChai.Api.Presentation.Endpoints
{
    public static class OrdersEndpoints
    {
        public static void MapOrdersEndpoints(this WebApplication app)
        {
            app.MapGet("/api/orders", async (AppDbContext db) =>
            {
                var orders = await db.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                    .ToListAsync();

                return Results.Ok(orders);
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("Orders");

            app.MapGet("/api/orders/{id}", async (int id, AppDbContext db) =>
            {
                var order = await db.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                    .FirstOrDefaultAsync(o => o.Id == id);

                return order is not null ? Results.Ok(order) : Results.NotFound();
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("Orders");

            app.MapPost("api/orders/", async (OrderDto orderDto, AppDbContext db) =>
            {
                var order = new Order
                {
                    CustomerName = orderDto.CustomerName,
                    Status = OrderStatus.Pending,
                    CreatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")),
                    UpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")),
                    OrderItems = orderDto.Items.Select(item => new OrderItem
                    {
                        MenuItemId = item.MenuItemId,
                        Quantity = item.Quantity,
                        PriceAtTheTime = db.MenuItems.FirstOrDefault(m => m.Id == item.MenuItemId)?.Price ?? 0
                    }).ToList()
                };

                db.Orders.Add(order);
                await db.SaveChangesAsync();

                return Results.Created($"/api/orders/{order.Id}", order);
            })
                .RequireAuthorization()
                .WithTags("Orders");

            app.MapPut("api/orders/{id}/status", async (int id, OrderStatusUpdateDto statusDto, AppDbContext db) =>
            {
                var order = await db.Orders.FindAsync(id);
                if (order is null)
                    return Results.NotFound();

                order.Status = statusDto.Status;
                order.UpdatedAt = DateTime.UtcNow;

                await db.SaveChangesAsync();
                return Results.Ok(order);
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" })
                .WithTags("Orders");
        }
    }
}
