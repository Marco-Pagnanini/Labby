using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Testcontainers.PostgreSql;

namespace Tenant.IntegrationTests;

/// <summary>
/// Runs the real Tenant API against an empty Postgres in Docker.
/// Keycloak is not started: the tests sign their own tokens, and the API checks them as usual.
/// </summary>
public class TenantApi : WebApplicationFactory<Program>
{
    private const string Issuer = "https://keycloak.test/realms/labby";

    private readonly SymmetricSecurityKey _signingKey = new(Guid.NewGuid().ToByteArray().Concat(Guid.NewGuid().ToByteArray()).ToArray());
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18.6").Build();

    public Task StartDatabaseAsync() => _postgres.StartAsync();

    /// <summary>Creates a client whose token is for the given audience and has the given "tenant-api" roles.</summary>
    public HttpClient CreateClientWithToken(string audience, params string[] roles)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = audience,
            Claims = new Dictionary<string, object>
            {
                ["resource_access"] = new Dictionary<string, object>
                {
                    ["tenant-api"] = new Dictionary<string, object> { ["roles"] = roles }
                }
            },
            SigningCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256)
        });

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Program.cs applies the migrations only in Development.
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:tenantdb", _postgres.GetConnectionString());

        // Replaces only what the API would download from Keycloak: the issuer and the signing key.
        builder.ConfigureTestServices(services =>
            services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Configuration = new OpenIdConnectConfiguration { Issuer = Issuer };
                options.Configuration.SigningKeys.Add(_signingKey);
            }));
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
