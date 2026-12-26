using FluentValidation;
using Menu.Application.Abstractions;
using Menu.Application.Abstractions.Repository;
using Menu.Application.Abstractions.Service;
using Menu.Application.Exceptions;
using Menu.Model;

namespace Menu.Application.Services;

public class CategoryService(
    ICategoryRepository repository, 
    IValidator<Category> validator,
    ICurrentTenant currentTenant
    ) : ICategoryService
{
    public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(category, cancellationToken);
        category.Id = Guid.NewGuid();
        category.TenantId = currentTenant.Id;
        await repository.AddAsync(category, cancellationToken);
        return category;
    }

    public async Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(category, cancellationToken);
        if (!await repository.ExistsAsync(category.Id, cancellationToken))
            return false;

        category.TenantId = currentTenant.Id;
        await repository.UpdateAsync(category, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!await repository.ExistsAsync(id, cancellationToken))
            return false;

        // Regola provvisoria: una categoria si elimina solo se è vuota.
        if (await repository.HasItemsAsync(id, cancellationToken))
            throw new CategoryNotEmptyException(id);

        await repository.DeleteAsync(id, cancellationToken);
        return true;
    }
}
