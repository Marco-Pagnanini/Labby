using Menu.Model;

namespace Menu.Application.Abstractions.Repository;

public interface IExtraRepository
{
    Task<List<Extra>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Extra>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    Task<Extra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Extra extra, CancellationToken cancellationToken = default);
    Task UpdateAsync(Extra extra, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
