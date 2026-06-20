using Application.Common.Interfaces;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Jobs.Commands.Handlers;

public sealed class UpdateJobCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateJobCommand, bool>
{
    public async Task<bool> Handle(UpdateJobCommand request, CancellationToken cancellationToken)
    {
        var job = await context.Jobs.FirstOrDefaultAsync(x => x.Id == request.JobId, cancellationToken);
        if (job is null)
        {
            return false;
        }

        job.CompanyId = request.CompanyId;
        job.Title = request.Title;
        job.Description = request.Description;
        job.Location = request.Location;
        job.EmploymentType = request.EmploymentType;
        job.SalaryMin = request.SalaryMin;
        job.SalaryMax = request.SalaryMax;
        if (job.Status == JobStatus.Draft)
        {
            job.Status = JobStatus.Draft;
        }

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
