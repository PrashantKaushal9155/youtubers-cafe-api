using Microsoft.AspNetCore.Authorization;
using YoutubersChai.Api.Application.Dtos;
using YoutubersChai.Api.Domain.Interfaces.IApplication;

namespace YoutubersChai.Api.Presentation.Endpoints
{
    public static class UserEndpoints
    {
        public static void MapLoginEndpoints(this WebApplication app)
        {
            app.MapPost("/api/login",async (LoginRequestDto request, IAuthService authService) =>
            {
                var result = await authService.LoginAsync(request);
                return result is null ? Results.Unauthorized() : Results.Ok(result);
            })
                .WithTags("User");

            app.MapPost("/api/user/register", async (UserRegisterRequestDto request, IAuthService service) =>
            {
                try
                {
                    await service.RegisterAsync(request);
                    return Results.Ok("User registered successfully.");
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            })
                .WithTags("User");

            app.MapPost("/api/admin/register", async (AdminRegisterRequestDto request, IAuthService authService) =>
            {
                try
                {
                    await authService.RegisterAsync(request, request.Role);
                    return Results.Ok("User registered successfully by Admin.");
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            })
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin"})
                .WithTags("User");
        }
    }
}
