using FluentValidation;
using Menu.Application.Abstractions;
using Menu.Application.Abstractions.Repository;
using Menu.Application.Abstractions.Service;
using Menu.Application.Exceptions;
using Menu.Model;

namespace Menu.Application.Services;

public class DishService(
    IDishRepository repository,
    ICategoryRepository categories,
    IValidator<Dish> validator,
    ICurrentTenant currentTenant
    ) : IDishService
{
    public Task<List<Dish>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task<List<Dish>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default) =>
        repository.GetByIdsAsync(ids, cancellationToken);

    public Task<Dish?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public async Task<Dish> AddAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(dish, cancellationToken);
        await EnsureCategoryExistsAsync(dish.CategoryId, cancellationToken);

        dish.Id = Guid.NewGuid();
        dish.TenantId = currentTenant.Id;
        await repository.AddAsync(dish, cancellationToken);
        return dish;
    }

    public async Task<bool> UpdateAsync(Dish dish, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(dish, cancellationToken);
        if (!await repository.ExistsAsync(dish.Id, cancellationToken))
            return false;

        await EnsureCategoryExistsAsync(dish.CategoryId, cancellationToken);
        dish.TenantId = currentTenant.Id;
        await repository.UpdateAsync(dish, cancellationToken);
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
