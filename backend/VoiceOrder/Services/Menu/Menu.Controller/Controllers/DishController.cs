using Menu.Application.Abstractions.Service;
using Menu.Application.Exceptions;
using Menu.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Menu.Controller.Controllers;

[ApiController]
[Authorize(Roles = "menu:read")]
[Route("api/v1/dishes")]
public class DishController(IDishService service) : ControllerBase
{
    /// <summary>GET /api/dishes?ids=a&amp;ids=b — solo gli elementi richiesti; senza ids, tutti.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Dish>>> GetAll([FromQuery] Guid[] ids, CancellationToken cancellationToken) =>
        ids.Length > 0
            ? await service.GetByIdsAsync(ids, cancellationToken)
            : await service.GetAllAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Dish>> GetById(Guid id, CancellationToken cancellationToken) =>
        await service.GetByIdAsync(id, cancellationToken) is { } dish ? dish : NotFound();

    [Authorize(Roles = "menu:write")]
    [HttpPost]
    public async Task<ActionResult<Dish>> Create(Dish dish, CancellationToken cancellationToken)
    {
        try
        {
            var created = await service.AddAsync(dish, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (CategoryNotFoundException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [Authorize(Roles = "menu:write")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Dish dish, CancellationToken cancellationToken)
    {
        dish.Id = id;
        try
        {
            return await service.UpdateAsync(dish, cancellationToken) ? NoContent() : NotFound();
        }
        catch (CategoryNotFoundException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [Authorize(Roles = "menu:write")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
