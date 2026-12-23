using Menu.Application.Abstractions.Repository;
using Menu.Infrastructure.Data;
using Menu.Model;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Repositories;

public class ExtraRepository(MenuDbContext context) : IExtraRepository
{
    public Task<List<Extra>> GetAllAsync(CancellationToken cancellationToken = default) =>
        context.Extras.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<List<Extra>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        context.Extras.AsNoTracking().Where(x => ids.Contains(x.Id)).OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<Extra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Extras.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Extras.AnyAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Extra extra, CancellationToken cancellationToken = default)
    {
        context.Extras.Add(extra);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Extra extra, CancellationToken cancellationToken = default)
    {
        context.Extras.Update(extra);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Extras.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
}
