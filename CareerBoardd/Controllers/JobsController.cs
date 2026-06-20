using Application.Jobs.Commands;
using Application.Jobs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CareerBoardd.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPublished(CancellationToken cancellationToken)
    {
        var jobs = await mediator.Send(new GetPublishedJobsQuery(), cancellationToken);
        return Ok(jobs);
    }

    [HttpGet("{jobId:int}")]
    public async Task<IActionResult> GetById(int jobId, CancellationToken cancellationToken)
    {
        var job = await mediator.Send(new GetJobByIdQuery(jobId), cancellationToken);
        return job is null ? NotFound() : Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateJobCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }

    [HttpPut("{jobId:int}")]
    public async Task<IActionResult> Update(int jobId, UpdateJobCommand command, CancellationToken cancellationToken)
    {
        if (jobId != command.JobId)
        {
            return BadRequest("Route id and body id do not match.");
        }

        var result = await mediator.Send(command, cancellationToken);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{jobId:int}")]
    public async Task<IActionResult> Delete(int jobId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteJobCommand(jobId), cancellationToken);
        return result ? NoContent() : NotFound();
    }

    [HttpPost("{jobId:int}/publish")]
    public async Task<IActionResult> Publish(int jobId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PublishJobCommand(jobId), cancellationToken);
        return result ? Ok() : NotFound();
    }
}
