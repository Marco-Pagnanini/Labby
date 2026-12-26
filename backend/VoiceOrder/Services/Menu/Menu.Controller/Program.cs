using System.Text.Json.Serialization;
using FluentValidation;
using Menu.Application.Abstractions;
using Menu.Application.Abstractions.Repository;
using Menu.Application.Abstractions.Service;
using Menu.Application.Services;
using Menu.Application.Validators;
using Menu.Controller;
using Menu.Infrastructure.Data;
using Menu.Infrastructure.Repositories;
using Menu.Model;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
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
builder.Services.AddScoped<IValidator<Category>, CategoryValidator>();
builder.Services.AddScoped<IValidator<Dish>, DishValidator>();
builder.Services.AddScoped<IValidator<Extra>, ExtraValidator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddKeycloakJwtBearer("keycloak", realm: "labby", options =>
    {
        options.Audience = "menu-api";
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    });
builder.Services.AddAuthorization(options =>
    options.AddPolicy(nameof(TenantRequired), policy => policy.AddRequirements(new TenantRequired())));
builder.Services.AddTransient<IClaimsTransformation, KeycloakRoles>();

// The restaurant of the call: from the token, or from the header of the voice agent.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentTenant>();
builder.Services.AddScoped<ICurrentTenant>(services => services.GetRequiredService<CurrentTenant>());
builder.Services.AddScoped<IAuthorizationHandler, TenantRequiredHandler>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Serve a Swagger per mostrare i nomi degli enum invece dei numeri.
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<KeycloakLoginInSwagger>());

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Menu v1");
        options.OAuthClientId("swagger");
        options.OAuthUsePkce();
    });

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<MenuDbContext>();
    await db.Database.MigrateAsync();

    // Set by the AppHost, so the tests still start with an empty menu.
    if (app.Configuration.GetValue<bool>("SampleMenu"))
        await SampleMenu.AddIfEmptyAsync(scope.ServiceProvider.GetRequiredService<DbContextOptions<MenuDbContext>>());
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapControllers().RequireAuthorization(nameof(TenantRequired));

app.Run();
