using System.Net;
using System.Net.Http.Json;
using Menu.Model;

namespace Menu.IntegrationTests;

public class CategoryApiTests
{
    private MenuApi _api;
    private HttpClient _client;

    [OneTimeSetUp]
    public async Task StartApi()
    {
        _api = new MenuApi();
        await _api.StartDatabaseAsync();
        _client = _api.CreateClientWithToken("menu-api", "menu:read", "menu:write");
    }

    [OneTimeTearDown]
    public async Task StopApi()
    {
        _client.Dispose();
        await _api.DisposeAsync();
    }

    [Test]
    public async Task Created_category_can_be_read_back()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/categories", new { name = "Pizze" });
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var saved = await _client.GetFromJsonAsync<Category>(response.Headers.Location);
        Assert.That(saved!.Name, Is.EqualTo("Pizze"));
    }
}
