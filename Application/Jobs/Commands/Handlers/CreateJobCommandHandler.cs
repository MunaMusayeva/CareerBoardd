using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Jobs.Commands.Handlers;

public sealed class CreateJobCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateJobCommand, int>
{
    public async Task<int> Handle(CreateJobCommand request, CancellationToken cancellationToken)
    {
        var job = new Job
        {
            CompanyId = request.CompanyId,
            CreatedByUserId = request.CreatedByUserId,
            Title = request.Title,
            Description = request.Description,
            Location = request.Location,
            EmploymentType = request.EmploymentType,
            SalaryMin = request.SalaryMin,
            SalaryMax = request.SalaryMax,
            Status = JobStatus.Draft
        };

        context.Jobs.Add(job);
        await context.SaveChangesAsync(cancellationToken);

        return job.Id;
    }
}
