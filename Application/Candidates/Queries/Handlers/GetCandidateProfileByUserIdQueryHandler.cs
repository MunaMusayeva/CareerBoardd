using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Candidates.Queries.Handlers;

public sealed class GetCandidateProfileByUserIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetCandidateProfileByUserIdQuery, CandidateProfileDto?>
{
    public async Task<CandidateProfileDto?> Handle(GetCandidateProfileByUserIdQuery request, CancellationToken cancellationToken)
    {
        return await context.CandidateProfiles.AsNoTracking().Where(x => x.UserId == request.UserId).ProjectTo<CandidateProfileDto>(mapper.ConfigurationProvider).FirstOrDefaultAsync(cancellationToken);
    }
}
