using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tenant.Application.Validators;
using Tenant.Infrastructure.Data;
using Tenant.Model;

namespace Tenant.IntegrationTests;

public class RestaurantApiTests
{
    private const string Restaurants = "/api/v1/restaurants";

    private TenantApi _api;
    private HttpClient _client;

    [SetUp]
    public async Task StartApi()
    {
        _api = new TenantApi();
        await _api.StartDatabaseAsync();
        _client = _api.CreateClientWithToken("tenant-api", "tenant:read", "tenant:write");
    }

    [TearDown]
    public async Task StopApi()
    {
        _client.Dispose();
        await _api.DisposeAsync();
    }

    [Test]
    public async Task New_restaurant_can_be_read_by_id_and_by_phone_number()
    {
        var response = await _client.PostAsJsonAsync(Restaurants, new { name = "Da Mario", phoneNumber = "+390710000000" });
        var created = await response.Content.ReadFromJsonAsync<Restaurant>();
        await _client.PostAsJsonAsync(Restaurants, new { name = "Da Luigi", phoneNumber = "+390710000001" });

        var byId = await _client.GetFromJsonAsync<Restaurant>(response.Headers.Location);
        var byPhone = await _client.GetFromJsonAsync<Restaurant>($"{Restaurants}?phone=%2B390710000000");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(created!.Id, Is.Not.EqualTo(Guid.Empty));
        Assert.That(byId!.Name, Is.EqualTo("Da Mario"));
        Assert.That(byPhone!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task Id_sent_by_the_caller_is_ignored()
    {
        var sent = new Restaurant { Id = Guid.NewGuid(), Name = "Da Mario", PhoneNumber = "+390710000000" };

        var response = await _client.PostAsJsonAsync(Restaurants, sent);
        var created = await response.Content.ReadFromJsonAsync<Restaurant>();

        Assert.That(created!.Id, Is.Not.EqualTo(sent.Id));
    }

    [Test]
    public async Task Phone_number_already_used_is_rejected()
    {
        await _client.PostAsJsonAsync(Restaurants, new { name = "Da Mario", phoneNumber = "+390710000000" });

        var response = await _client.PostAsJsonAsync(Restaurants, new { name = "Da Luigi", phoneNumber = "+390710000000" });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
    }

    [TestCase("", "+390710000000", "Name")]
    [TestCase("Da Mario", "", "PhoneNumber")]
    [TestCase("Da Mario", "0710000000", "PhoneNumber")]
    [TestCase("Da Mario", "+39 071 0000000", "PhoneNumber")]
    public async Task Invalid_restaurant_is_rejected_with_the_reason(string name, string phoneNumber, string field)
    {
        var response = await _client.PostAsJsonAsync(Restaurants, new { name, phoneNumber });
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(problem!.Title, Is.EqualTo("Invalid data"));
        Assert.That(problem.Errors.Keys, Is.EqualTo(new[] { field }));
    }

    [TestCase("/api/v1/restaurants/00000000-0000-0000-0000-000000000001")]
    [TestCase("/api/v1/restaurants?phone=%2B390719999999")]
    public async Task Unknown_restaurant_is_not_found(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task Sample_restaurants_are_valid_and_are_added_only_once()
    {
        using var scope = _api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TenantDbContext>();

        await SampleRestaurants.AddIfEmptyAsync(db);
        await SampleRestaurants.AddIfEmptyAsync(db);
        var restaurants = await db.Restaurants.ToListAsync();

        Assert.That(restaurants, Has.Count.EqualTo(2));
        Assert.That(restaurants.Select(restaurant => new RestaurantValidator().Validate(restaurant).IsValid), Is.All.True);
    }
}
