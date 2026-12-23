using Menu.Application.Abstractions.Repository;
using Menu.Infrastructure.Data;
using Menu.Model;
using Microsoft.EntityFrameworkCore;

namespace Menu.Infrastructure.Repositories;

public class CategoryRepository(MenuDbContext context) : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default) =>
        context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Categories.AnyAsync(c => c.Id == id, cancellationToken);

    public async Task<bool> HasItemsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Dishes.AnyAsync(d => d.CategoryId == id, cancellationToken)
        || await context.Extras.AnyAsync(e => e.CategoryId == id, cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Categories.Where(c => c.Id == id).ExecuteDeleteAsync(cancellationToken);
}
