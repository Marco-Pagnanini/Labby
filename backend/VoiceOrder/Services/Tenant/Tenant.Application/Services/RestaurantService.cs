using FluentValidation;
using Tenant.Application.Abstractions.Repository;
using Tenant.Application.Abstractions.Service;
using Tenant.Model;

namespace Tenant.Application.Services;

public class RestaurantService(
    IRestaurantRepository repository,
    IValidator<Restaurant> validator
    ) : IRestaurantService
{
    public Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<Restaurant?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default) =>
        repository.GetByPhoneNumberAsync(phoneNumber, cancellationToken);

    public async Task<Restaurant> AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(restaurant, cancellationToken);
        // Always a new Id, even if the caller sends one.
        restaurant.Id = Guid.NewGuid();
        await repository.AddAsync(restaurant, cancellationToken);
        return restaurant;
    }
}
