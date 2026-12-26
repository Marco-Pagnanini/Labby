using Tenant.Model;

namespace Tenant.Application.Abstractions.Service;

public interface IRestaurantService
{
    Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Restaurant?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
    Task<Restaurant> AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default);
}
