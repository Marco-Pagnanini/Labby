using System.Net;
using System.Net.Http.Json;

namespace Tenant.IntegrationTests;

public class AuthorizationTests
{
    private const string UnknownRestaurant = "/api/v1/restaurants/00000000-0000-0000-0000-000000000001";

    private TenantApi _api;

    [OneTimeSetUp]
    public async Task StartApi()
    {
        _api = new TenantApi();
        await _api.StartDatabaseAsync();
    }

    [OneTimeTearDown]
    public async Task StopApi() => await _api.DisposeAsync();

    [Test]
    public async Task Request_without_token_is_rejected()
    {
        using var client = _api.CreateClient();

        var response = await client.GetAsync(UnknownRestaurant);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Token_for_another_service_is_rejected()
    {
        using var client = _api.CreateClientWithToken("menu-api", "tenant:read");

        var response = await client.GetAsync(UnknownRestaurant);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Token_without_roles_cannot_read()
    {
        using var client = _api.CreateClientWithToken("tenant-api");

        var response = await client.GetAsync(UnknownRestaurant);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task Read_only_token_cannot_create_a_restaurant()
    {
        using var client = _api.CreateClientWithToken("tenant-api", "tenant:read");

        var response = await client.PostAsJsonAsync("/api/v1/restaurants", new { name = "Da Mario", phoneNumber = "+390710000000" });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
