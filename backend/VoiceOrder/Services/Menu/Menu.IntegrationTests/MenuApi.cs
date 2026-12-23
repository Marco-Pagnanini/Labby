using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Menu.IntegrationTests;

/// <summary>
/// Runs the real Menu API against an empty Postgres in Docker.
/// </summary>
public class MenuApi : WebApplicationFactory<Program>
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18.6").Build();

    public Task StartDatabaseAsync() => _postgres.StartAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Program.cs applies the migrations only in Development.
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:menudb", _postgres.GetConnectionString());
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
