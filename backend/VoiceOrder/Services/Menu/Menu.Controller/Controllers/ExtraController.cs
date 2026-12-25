using Menu.Application.Abstractions.Service;
using Menu.Application.Exceptions;
using Menu.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Menu.Controller.Controllers;

[ApiController]
[Authorize(Roles = "menu:read")]
[Route("api/v1/extras")]
public class ExtraController(IExtraService service) : ControllerBase
{
    /// <summary>GET /api/extras?ids=a&amp;ids=b — solo gli elementi richiesti; senza ids, tutti.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Extra>>> GetAll([FromQuery] Guid[] ids, CancellationToken cancellationToken) =>
        ids.Length > 0
            ? await service.GetByIdsAsync(ids, cancellationToken)
            : await service.GetAllAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Extra>> GetById(Guid id, CancellationToken cancellationToken) =>
        await service.GetByIdAsync(id, cancellationToken) is { } extra ? extra : NotFound();

    [Authorize(Roles = "menu:write")]
    [HttpPost]
    public async Task<ActionResult<Extra>> Create(Extra extra, CancellationToken cancellationToken)
    {
        try
        {
            var created = await service.AddAsync(extra, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (CategoryNotFoundException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    [Authorize(Roles = "menu:write")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Extra extra, CancellationToken cancellationToken)
    {
        extra.Id = id;
        try
        {
            return await service.UpdateAsync(extra, cancellationToken) ? NoContent() : NotFound();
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
