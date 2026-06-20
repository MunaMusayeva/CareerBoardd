using Application.Applications.Commands;
using Application.Applications.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CareerBoardd.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var applications = await mediator.Send(new GetApplicationsQuery(), cancellationToken);
        return Ok(applications);
    }

    [HttpPost]
    public async Task<IActionResult> Apply(ApplyForJobCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }
}
