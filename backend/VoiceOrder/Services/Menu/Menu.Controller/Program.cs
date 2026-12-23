using System.Text.Json.Serialization;
using Menu.Application.Abstractions.Repository;
using Menu.Application.Abstractions.Service;
using Menu.Application.Services;
using Menu.Infrastructure.Data;
using Menu.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// La connection string "menudb" la passa l'AppHost.
builder.Services.AddDbContext<MenuDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("menudb")));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IDishRepository, DishRepository>();
builder.Services.AddScoped<IExtraRepository, ExtraRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IExtraService, ExtraService>();
builder.Services.AddScoped<IMenuService, MenuService>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Serve a Swagger per mostrare i nomi degli enum invece dei numeri.
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Menu v1");
    });

    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<MenuDbContext>().Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();
