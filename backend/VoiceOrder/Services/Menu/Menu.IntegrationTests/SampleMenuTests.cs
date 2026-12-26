using Menu.Application.Validators;
using Menu.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Menu.IntegrationTests;

public class SampleMenuTests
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
    public async Task Sample_menu_is_valid_and_is_added_only_once()
    {
        using var scope = _api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MenuDbContext>();
        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<MenuDbContext>>();

        // Here there is no call, so the filters are off: these are the dishes of every restaurant.
        await SampleMenu.AddIfEmptyAsync(options);
        var dishes = await db.Dishes.IgnoreQueryFilters().ToListAsync();
        var extras = await db.Extras.IgnoreQueryFilters().ToListAsync();
        await SampleMenu.AddIfEmptyAsync(options);

        Assert.That(dishes.Select(dish => dish.TenantId).Distinct(), Is.EquivalentTo(new[] { SampleMenu.DaMario, SampleMenu.DaLuigi }));
        Assert.That(dishes.Select(dish => new DishValidator().Validate(dish).IsValid), Is.All.True);
        Assert.That(extras.Select(extra => new ExtraValidator().Validate(extra).IsValid), Is.All.True);
        Assert.That(await db.Dishes.IgnoreQueryFilters().CountAsync(), Is.EqualTo(dishes.Count));
    }
}
