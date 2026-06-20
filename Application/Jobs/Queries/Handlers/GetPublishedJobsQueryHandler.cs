using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Jobs.Queries.Handlers;

public sealed class GetPublishedJobsQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetPublishedJobsQuery, IReadOnlyList<JobDto>>
{
    public async Task<IReadOnlyList<JobDto>> Handle(GetPublishedJobsQuery request, CancellationToken cancellationToken)
    {
        var jobs = await context.Jobs
            .AsNoTracking()
            .Where(x => x.Status == JobStatus.Published)
            .ProjectTo<JobDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return jobs;
    }
}
