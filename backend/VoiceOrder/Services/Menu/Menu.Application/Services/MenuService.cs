using Menu.Application.Abstractions.Repository;
using Menu.Application.Abstractions.Service;
using Menu.Application.Models;

namespace Menu.Application.Services;

public class MenuService(ICategoryRepository categories, IDishRepository dishes, IExtraRepository extras) : IMenuService
{
    public async Task<List<CategoryMenu>> GetMenuAsync(CancellationToken cancellationToken = default)
    {
        var allCategories = await categories.GetAllAsync(cancellationToken);
        var dishesByCategory = (await dishes.GetAllAsync(cancellationToken)).ToLookup(d => d.CategoryId);
        var extrasByCategory = (await extras.GetAllAsync(cancellationToken)).ToLookup(e => e.CategoryId);

        return allCategories
            .Select(c => new CategoryMenu(c.Id, c.Name, dishesByCategory[c.Id], extrasByCategory[c.Id]))
            .ToList();
    }
}
