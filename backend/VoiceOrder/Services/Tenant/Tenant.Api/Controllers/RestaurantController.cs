using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tenant.Api.Data;
using Tenant.Api.Models;

namespace Tenant.Api.Controllers;

[ApiController]
[Authorize(Roles = "tenant:read")]
[Route("api/v1/restaurants")]
public class RestaurantController(TenantDbContext db, IValidator<Restaurant> validator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Restaurant>> GetById(Guid id, CancellationToken cancellationToken) =>
        await db.Restaurants.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken)
            is { } restaurant ? restaurant : NotFound();

    /// <summary>The restaurant of the number that was called. In the address the + is written %2B.</summary>
    [HttpGet]
    public async Task<ActionResult<Restaurant>> GetByPhone([FromQuery] string phone, CancellationToken cancellationToken) =>
        await db.Restaurants.AsNoTracking().FirstOrDefaultAsync(r => r.PhoneNumber == phone, cancellationToken)
            is { } restaurant ? restaurant : NotFound();

    [Authorize(Roles = "tenant:write")]
    [HttpPost]
    public async Task<ActionResult<Restaurant>> Create(Restaurant restaurant, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(restaurant, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary())
            {
                Title = "Invalid data",
                Status = StatusCodes.Status400BadRequest
            });

        // Always a new Id, even if the caller sends one.
        restaurant.Id = Guid.NewGuid();
        db.Restaurants.Add(restaurant);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        // The database refuses a number already used, even when two requests arrive together.
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Problem("Another restaurant already uses this phone number", statusCode: StatusCodes.Status409Conflict);
        }

        return CreatedAtAction(nameof(GetById), new { id = restaurant.Id }, restaurant);
    }
}
