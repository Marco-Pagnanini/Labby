using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tenant.Application.Abstractions.Service;
using Tenant.Application.Exceptions;
using Tenant.Model;

namespace Tenant.Controller.Controllers;

[ApiController]
[Authorize(Roles = "tenant:read")]
[Route("api/v1/restaurants")]
public class RestaurantController(IRestaurantService service) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Restaurant>> GetById(Guid id, CancellationToken cancellationToken) =>
        await service.GetByIdAsync(id, cancellationToken) is { } restaurant ? restaurant : NotFound();

    /// <summary>The restaurant of the number that was called. In the address the + is written %2B.</summary>
    [HttpGet]
    public async Task<ActionResult<Restaurant>> GetByPhoneNumber([FromQuery] string phone, CancellationToken cancellationToken) =>
        await service.GetByPhoneNumberAsync(phone, cancellationToken) is { } restaurant ? restaurant : NotFound();

    [Authorize(Roles = "tenant:write")]
    [HttpPost]
    public async Task<ActionResult<Restaurant>> Create(Restaurant restaurant, CancellationToken cancellationToken)
    {
        try
        {
            var created = await service.AddAsync(restaurant, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (PhoneNumberAlreadyUsedException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
