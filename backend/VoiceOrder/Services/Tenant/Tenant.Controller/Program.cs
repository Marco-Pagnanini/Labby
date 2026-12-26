using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Tenant.Application.Abstractions.Repository;
using Tenant.Application.Abstractions.Service;
using Tenant.Application.Services;
using Tenant.Application.Validators;
using Tenant.Controller;
using Tenant.Infrastructure.Data;
using Tenant.Infrastructure.Repositories;
using Tenant.Model;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// The database is shared with Menu: Tenant keeps its table and its migration history in its own schema.
builder.Services.AddDbContext<TenantDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("menudb"),
        postgres => postgres.MigrationsHistoryTable("__EFMigrationsHistory", TenantDbContext.Schema)));

builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IValidator<Restaurant>, RestaurantValidator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddKeycloakJwtBearer("keycloak", realm: "labby", options =>
    {
        options.Audience = "tenant-api";
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    });
builder.Services.AddAuthorization();
builder.Services.AddTransient<IClaimsTransformation, KeycloakRoles>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();

builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<KeycloakLoginInSwagger>());

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Tenant v1");
        options.OAuthClientId("swagger");
        options.OAuthUsePkce();
    });

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TenantDbContext>();
    await db.Database.MigrateAsync();

    // Set by the AppHost, so the tests still start without restaurants.
    if (app.Configuration.GetValue<bool>("SampleRestaurants"))
        await SampleRestaurants.AddIfEmptyAsync(db);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();
