using System.Net;
using System.Net.Http.Json;
using Menu.Application.Abstractions;
using Menu.Application.Models;
using Menu.Infrastructure.Data;
using Menu.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Menu.IntegrationTests;

/// <summary>Two restaurants in the same database: one must never see or change the menu of the other.</summary>
public class TenantTests
{
    private static readonly Guid DaMario = SampleMenu.DaMario;
    private static readonly Guid DaLuigi = SampleMenu.DaLuigi;

    private MenuApi _api;
    private HttpClient _mario;
    private HttpClient _luigi;
    private Category _category;
    private Dish _dish;
    private Extra _extra;

    [OneTimeSetUp]
    public async Task StartApi()
    {
        _api = new MenuApi();
        await _api.StartDatabaseAsync();
        _mario = _api.CreateOwner(DaMario);
        _luigi = _api.CreateOwner(DaLuigi);

        _category = await CreateAsync<Category>(_mario, "categories", new { name = "Pizze" });
        _dish = await CreateAsync<Dish>(_mario, "dishes", new { categoryId = _category.Id, name = "Margherita", price = 6.50m });
        _extra = await CreateAsync<Extra>(_mario, "extras", new { categoryId = _category.Id, name = "Bufala", price = 2m });
    }

    [OneTimeTearDown]
    public async Task StopApi()
    {
        _mario.Dispose();
        _luigi.Dispose();
        await _api.DisposeAsync();
    }

    [Test]
    public async Task Owner_sees_only_the_menu_of_the_restaurant()
    {
        var menuOfMario = await _mario.GetFromJsonAsync<List<CategoryMenu>>("/api/v1/menu");
        var menuOfLuigi = await _luigi.GetFromJsonAsync<List<CategoryMenu>>("/api/v1/menu");

        Assert.That(menuOfMario!.SelectMany(category => category.Dishes).Select(dish => dish.Id), Does.Contain(_dish.Id));
        Assert.That(menuOfLuigi!.SelectMany(category => category.Dishes).Select(dish => dish.Id), Does.Not.Contain(_dish.Id));
    }

    [Test]
    public async Task Lists_do_not_contain_the_items_of_another_restaurant()
    {
        var categories = await _luigi.GetFromJsonAsync<List<Category>>("/api/v1/categories");
        var dishes = await _luigi.GetFromJsonAsync<List<Dish>>($"/api/v1/dishes?ids={_dish.Id}");
        var extras = await _luigi.GetFromJsonAsync<List<Extra>>($"/api/v1/extras?ids={_extra.Id}");

        Assert.That(categories!.Select(category => category.TenantId), Has.None.EqualTo(DaMario));
        Assert.That(dishes, Is.Empty);
        Assert.That(extras, Is.Empty);
    }

    [Test]
    public async Task Items_of_another_restaurant_are_not_found()
    {
        foreach (var path in new[] { $"categories/{_category.Id}", $"dishes/{_dish.Id}", $"extras/{_extra.Id}" })
        {
            var item = new { name = "Changed", categoryId = _category.Id, price = 1m };

            Assert.That((await _luigi.GetAsync($"/api/v1/{path}")).StatusCode, Is.EqualTo(HttpStatusCode.NotFound), $"GET {path}");
            Assert.That((await _luigi.PutAsJsonAsync($"/api/v1/{path}", item)).StatusCode, Is.EqualTo(HttpStatusCode.NotFound), $"PUT {path}");
            Assert.That((await _luigi.DeleteAsync($"/api/v1/{path}")).StatusCode, Is.EqualTo(HttpStatusCode.NotFound), $"DELETE {path}");
        }

        var dish = await _mario.GetFromJsonAsync<Dish>($"/api/v1/dishes/{_dish.Id}");
        Assert.That(dish!.Name, Is.EqualTo("Margherita"));
    }

    [Test]
    public async Task Restaurant_sent_in_the_json_is_ignored()
    {
        var created = await CreateAsync<Category>(_luigi, "categories", new { name = "Primi", tenantId = DaMario });
        await _luigi.PutAsJsonAsync($"/api/v1/categories/{created.Id}", new { name = "Secondi", tenantId = DaMario });

        var saved = await _luigi.GetFromJsonAsync<Category>($"/api/v1/categories/{created.Id}");

        Assert.That(created.TenantId, Is.EqualTo(DaLuigi));
        Assert.That(saved!.TenantId, Is.EqualTo(DaLuigi));
        Assert.That(saved.Name, Is.EqualTo("Secondi"));
    }

    [Test]
    public async Task Changed_items_stay_in_the_restaurant()
    {
        var dish = await CreateAsync<Dish>(_mario, "dishes", new { categoryId = _category.Id, name = "Marinara", price = 5m });
        var extra = await CreateAsync<Extra>(_mario, "extras", new { categoryId = _category.Id, name = "Olive", price = 1m });

        await _mario.PutAsJsonAsync($"/api/v1/dishes/{dish.Id}", new { categoryId = _category.Id, name = "Marinara", price = 5.50m });
        await _mario.PutAsJsonAsync($"/api/v1/extras/{extra.Id}", new { categoryId = _category.Id, name = "Olive", price = 1.50m });

        Assert.That((await _mario.GetFromJsonAsync<Dish>($"/api/v1/dishes/{dish.Id}"))!.Price, Is.EqualTo(5.50m));
        Assert.That((await _mario.GetFromJsonAsync<Extra>($"/api/v1/extras/{extra.Id}"))!.Price, Is.EqualTo(1.50m));
    }

    [Test]
    public async Task Category_of_another_restaurant_cannot_be_used()
    {
        var response = await _luigi.PostAsJsonAsync("/api/v1/dishes", new { categoryId = _category.Id, name = "Diavola", price = 8m });

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Database_refuses_a_dish_in_the_category_of_another_restaurant()
    {
        using var scope = _api.Services.CreateScope();
        await using var db = new MenuDbContext(scope.ServiceProvider.GetRequiredService<DbContextOptions<MenuDbContext>>(), new Tenant(DaLuigi));
        db.Dishes.Add(new Dish { TenantId = DaLuigi, CategoryId = _category.Id, Name = "Diavola", Price = 8m });

        Assert.That(async () => await db.SaveChangesAsync(), Throws.InstanceOf<DbUpdateException>());
    }

    [Test]
    public async Task Owner_without_a_restaurant_is_refused()
    {
        using var client = _api.CreateOwnerWithoutRestaurant();
        client.DefaultRequestHeaders.Add("X-Tenant-Id", DaMario.ToString());

        var response = await client.GetAsync("/api/v1/menu");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    public async Task Header_of_an_owner_is_ignored()
    {
        using var luigi = _api.CreateOwner(DaLuigi);
        luigi.DefaultRequestHeaders.Add("X-Tenant-Id", DaMario.ToString());

        var response = await luigi.GetAsync($"/api/v1/dishes/{_dish.Id}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task Voice_agent_reads_the_restaurant_of_the_header()
    {
        using var agent = _api.CreateVoiceAgent();
        agent.DefaultRequestHeaders.Add("X-Tenant-Id", DaMario.ToString());

        var response = await agent.GetAsync($"/api/v1/dishes/{_dish.Id}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [TestCase(null)]
    [TestCase("Da Mario")]
    [TestCase("00000000-0000-0000-0000-000000000000")]
    public async Task Voice_agent_without_a_valid_restaurant_is_refused(string? header)
    {
        using var agent = _api.CreateVoiceAgent();
        if (header is not null)
            agent.DefaultRequestHeaders.Add("X-Tenant-Id", header);

        var response = await agent.GetAsync("/api/v1/menu");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    private static async Task<T> CreateAsync<T>(HttpClient client, string path, object item)
    {
        var response = await client.PostAsJsonAsync($"/api/v1/{path}", item);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private record Tenant(Guid Id) : ICurrentTenant;
}
