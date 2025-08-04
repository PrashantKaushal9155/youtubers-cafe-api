using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Youtuber_sChai.Api.Domain.Validators;
using Youtuber_sChai.Api.Endpoints;
using YoutubersChai.Api.Domain.Models;
using YoutubersChai.Api.Endpoints;
using YoutubersChai.Api.Infrastructure.Data;

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IValidator<Category>,CategoryValidator>();
builder.Services.AddScoped<IValidator<MenuItem>,MenuItemValidator>();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapCategoryEndpoints();
app.MapMenuItemEndpoints();
app.MapOrdersEndpoints();
app.UseStaticFiles();
DbSeeder.SeedData(app);
app.UseCors(MyAllowSpecificOrigins);
app.Run();
