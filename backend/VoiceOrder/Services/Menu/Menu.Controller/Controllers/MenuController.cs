using Menu.Application.Abstractions.Service;
using Menu.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Menu.Controller.Controllers;

[ApiController]
[Authorize(Roles = "menu:read")]
[Route("api/v1/menu")]
public class MenuController(IMenuService service) : ControllerBase
{
    /// <summary>GET /api/menu — tutto il menù: categorie con i loro piatti ed extra.</summary>
    [HttpGet]
    public async Task<ActionResult<List<CategoryMenu>>> Get(CancellationToken cancellationToken) =>
        await service.GetMenuAsync(cancellationToken);
}
