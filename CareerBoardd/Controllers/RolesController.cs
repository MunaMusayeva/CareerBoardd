using Application.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CareerBoardd.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var roles = await mediator.Send(new GetRolesQuery(), cancellationToken);
        return Ok(roles);
    }
}
