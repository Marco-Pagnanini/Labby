using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tenant.Application.Abstractions.Repository;
using Tenant.Application.Exceptions;
using Tenant.Infrastructure.Data;
using Tenant.Model;

namespace Tenant.Infrastructure.Repositories;

public class RestaurantRepository(TenantDbContext context) : IRestaurantRepository
{
    public Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Restaurants.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<Restaurant?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default) =>
        context.Restaurants.AsNoTracking().FirstOrDefaultAsync(r => r.PhoneNumber == phoneNumber, cancellationToken);

    public async Task AddAsync(Restaurant restaurant, CancellationToken cancellationToken = default)
    {
        context.Restaurants.Add(restaurant);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        // The database refuses a number already used, even when two requests arrive together.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new PhoneNumberAlreadyUsedException(restaurant.PhoneNumber);
        }
    }
}
