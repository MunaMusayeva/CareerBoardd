using Application.Common.Interfaces;
using Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Applications.Queries.Handlers;

public sealed class GetApplicationsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetApplicationsQuery, IReadOnlyList<JobApplicationDto>>
{
    public async Task<IReadOnlyList<JobApplicationDto>> Handle(GetApplicationsQuery request, CancellationToken cancellationToken)
    {
        return await context.JobApplications
            .AsNoTracking()
            .Select(x => new JobApplicationDto(
                x.Id,
                x.JobId,
                x.CandidateUserId,
                x.Status,
                x.CreatedAt
            ))
            .ToListAsync(cancellationToken);
    }
}
