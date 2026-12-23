using Menu.Model;

namespace Menu.Application.Abstractions.Service;

public interface IExtraService
{
    Task<List<Extra>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Extra>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    Task<Extra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Extra> AddAsync(Extra extra, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Extra extra, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
