using System.Net;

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
    public async Task Read_only_token_can_read_the_menu()
    {
        using var client = _api.CreateClientWithToken("menu-api", "menu:read");

        var response = await client.GetAsync("/api/v1/menu");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    // The id does not have to exist: the permission is checked first.
    [TestCase("POST", "/api/v1/categories")]
    [TestCase("PUT", "/api/v1/categories/00000000-0000-0000-0000-000000000001")]
    [TestCase("DELETE", "/api/v1/categories/00000000-0000-0000-0000-000000000001")]
    [TestCase("POST", "/api/v1/dishes")]
    [TestCase("PUT", "/api/v1/dishes/00000000-0000-0000-0000-000000000001")]
    [TestCase("DELETE", "/api/v1/dishes/00000000-0000-0000-0000-000000000001")]
    [TestCase("POST", "/api/v1/extras")]
    [TestCase("PUT", "/api/v1/extras/00000000-0000-0000-0000-000000000001")]
    [TestCase("DELETE", "/api/v1/extras/00000000-0000-0000-0000-000000000001")]
    public async Task Read_only_token_cannot_change_the_menu(string method, string path)
    {
        using var client = _api.CreateClientWithToken("menu-api", "menu:read");
        using var request = new HttpRequestMessage(HttpMethod.Parse(method), path);

        var response = await client.SendAsync(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }
}
