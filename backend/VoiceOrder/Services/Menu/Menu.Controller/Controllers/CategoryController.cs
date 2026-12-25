using Menu.Application.Abstractions.Service;
using Menu.Application.Exceptions;
using Menu.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Menu.Controller.Controllers;

[ApiController]
[Authorize(Roles = "menu:read")]
[Route("api/v1/categories")]
public class CategoryController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Category>>> GetAll(CancellationToken cancellationToken) =>
        await service.GetAllAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Category>> GetById(Guid id, CancellationToken cancellationToken) =>
        await service.GetByIdAsync(id, cancellationToken) is { } category ? category : NotFound();

    [Authorize(Roles = "menu:write")]
    [HttpPost]
    public async Task<ActionResult<Category>> Create(Category category, CancellationToken cancellationToken)
    {
        var created = await service.AddAsync(category, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "menu:write")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Category category, CancellationToken cancellationToken)
    {
        category.Id = id;
        return await service.UpdateAsync(category, cancellationToken) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "menu:write")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return await service.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
        }
        catch (CategoryNotEmptyException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
