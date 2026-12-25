using System.Net;
using System.Net.Http.Json;

namespace Menu.IntegrationTests;

public class AuthorizationTests
{
    private MenuApi _api;

    [OneTimeSetUp]
    public async Task StartApi()
    {
        _api = new MenuApi();
        await _api.StartDatabaseAsync();
    }

    [OneTimeTearDown]
    public async Task StopApi() => await _api.DisposeAsync();

    [Test]
    public async Task Request_without_token_is_rejected()
    {
        using var client = _api.CreateClient();

        var response = await client.GetAsync("/api/v1/menu");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Token_for_another_service_is_rejected()
    {
        using var client = _api.CreateClientWithToken("other-api", "menu:read");

        var response = await client.GetAsync("/api/v1/menu");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task Read_only_token_can_read_but_not_write()
    {
        using var client = _api.CreateClientWithToken("menu-api", "menu:read");

        var read = await client.GetAsync("/api/v1/menu");
        var write = await client.PostAsJsonAsync("/api/v1/categories", new { name = "Pizze" });

        Assert.That(read.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(write.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
