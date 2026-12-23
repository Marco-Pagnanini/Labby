using Menu.Model;

namespace Menu.Application.Abstractions.Repository;

public interface IDishRepository
{
    Task<List<Dish>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Dish>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    Task<Dish?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Dish dish, CancellationToken cancellationToken = default);
    Task UpdateAsync(Dish dish, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
