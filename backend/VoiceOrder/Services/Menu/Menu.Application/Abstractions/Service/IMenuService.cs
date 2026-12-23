using Menu.Application.Models;

namespace Menu.Application.Abstractions.Service;

public interface IMenuService
{
    Task<List<CategoryMenu>> GetMenuAsync(CancellationToken cancellationToken = default);
}
