using Menu.Model;

namespace Menu.Application.Abstractions.Service;

public interface IDishService
{
    Task<List<Dish>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Dish>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    Task<Dish?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Dish> AddAsync(Dish dish, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Dish dish, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
