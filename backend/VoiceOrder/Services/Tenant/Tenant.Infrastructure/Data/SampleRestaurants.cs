using Microsoft.EntityFrameworkCore;
using Tenant.Model;

namespace Tenant.Infrastructure.Data;

/// <summary>
/// Two restaurants, to have something to work with on a new computer.
/// </summary>
public static class SampleRestaurants
{
    // Always the same Ids, so the other services can use them in their sample data.
    public static readonly Guid DaMario = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DaLuigi = Guid.Parse("22222222-2222-2222-2222-222222222222");

    /// <summary>Adds the sample restaurants, but only if there are no restaurants yet.</summary>
    public static async Task AddIfEmptyAsync(TenantDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Restaurants.AnyAsync(cancellationToken))
            return;

        db.Restaurants.AddRange(
            new Restaurant { Id = DaMario, Name = "Da Mario", PhoneNumber = "+390710000000" },
            new Restaurant { Id = DaLuigi, Name = "Da Luigi", PhoneNumber = "+390710000001" });

        await db.SaveChangesAsync(cancellationToken);
    }
}
