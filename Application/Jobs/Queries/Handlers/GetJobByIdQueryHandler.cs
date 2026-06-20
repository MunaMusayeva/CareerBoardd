using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Jobs.Queries.Handlers;

public sealed class GetJobByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetJobByIdQuery, JobDto?>
{
    public async Task<JobDto?> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
    {
        return await context.Jobs
            .AsNoTracking()
            .Where(x => x.Id == request.JobId)
            .ProjectTo<JobDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
