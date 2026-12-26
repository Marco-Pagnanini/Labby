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

        await SampleMenu.AddIfEmptyAsync(db);
        var dishes = await db.Dishes.ToListAsync();
        var extras = await db.Extras.ToListAsync();
        await SampleMenu.AddIfEmptyAsync(db);

        Assert.That(dishes, Is.Not.Empty);
        Assert.That(dishes.Select(dish => new DishValidator().Validate(dish).IsValid), Is.All.True);
        Assert.That(extras.Select(extra => new ExtraValidator().Validate(extra).IsValid), Is.All.True);
        Assert.That(await db.Dishes.CountAsync(), Is.EqualTo(dishes.Count));
    }
}
