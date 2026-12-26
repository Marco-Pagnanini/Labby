using FluentValidation;
using Menu.Application.Abstractions;
using Menu.Application.Abstractions.Repository;
using Menu.Application.Abstractions.Service;
using Menu.Application.Exceptions;
using Menu.Model;

namespace Menu.Application.Services;

public class ExtraService(
    IExtraRepository repository,
    ICategoryRepository categories,
    IValidator<Extra> validator,
    ICurrentTenant currentTenant
    ) : IExtraService
{
    public Task<List<Extra>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<List<Extra>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        repository.GetByIdsAsync(ids, cancellationToken);

    public Task<Extra?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public async Task<Extra> AddAsync(Extra extra, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(extra, cancellationToken);
        await EnsureCategoryExistsAsync(extra.CategoryId, cancellationToken);

        extra.Id = Guid.NewGuid();
        extra.TenantId = currentTenant.Id;
        await repository.AddAsync(extra, cancellationToken);
        return extra;
    }

    public async Task<bool> UpdateAsync(Extra extra, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(extra, cancellationToken);
        if (!await repository.ExistsAsync(extra.Id, cancellationToken))
            return false;

        await EnsureCategoryExistsAsync(extra.CategoryId, cancellationToken);
        extra.TenantId = currentTenant.Id;
        await repository.UpdateAsync(extra, cancellationToken);
        return true;
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);

    private async Task EnsureCategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        if (!await categories.ExistsAsync(categoryId, cancellationToken))
            throw new CategoryNotFoundException(categoryId);
    }
}
