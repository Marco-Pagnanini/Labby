using Menu.Application.Abstractions.Repository;
using Menu.Infrastructure.Data;
using Menu.Model;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Repositories;

public class DishRepository(MenuDbContext context) : IDishRepository
{
    public Task<List<Dish>> GetAllAsync(CancellationToken cancellationToken = default) =>
        context.Dishes.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<List<Dish>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        context.Dishes.AsNoTracking().Where(x => ids.Contains(x.Id)).OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<Dish?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Dishes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Dishes.AnyAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        context.Dishes.Add(dish);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        context.Dishes.Update(dish);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Dishes.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
}
