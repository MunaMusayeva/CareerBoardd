using Application.Companies.Commands;
using Application.Companies.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CareerBoardd.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var companies = await mediator.Send(new GetCompaniesQuery(), cancellationToken);
        return Ok(companies);
    }

    [HttpGet("{companyId:int}")]
    public async Task<IActionResult> GetById(int companyId, CancellationToken cancellationToken)
    {
        var company = await mediator.Send(new GetCompanyByIdQuery(companyId), cancellationToken);
        return company is null ? NotFound() : Ok(company);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCompanyCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }

    [HttpPut("{companyId:int}")]
    public async Task<IActionResult> Update(int companyId, UpdateCompanyCommand command, CancellationToken cancellationToken)
    {
        if (companyId != command.CompanyId) return BadRequest("Route id and body id do not match.");
        var result = await mediator.Send(command, cancellationToken);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{companyId:int}")]
    public async Task<IActionResult> Delete(int companyId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteCompanyCommand(companyId), cancellationToken);
        return result ? NoContent() : NotFound();
    }
}
