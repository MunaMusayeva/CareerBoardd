using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Candidates.Commands.Handlers;

public sealed class UpsertCandidateProfileCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpsertCandidateProfileCommand, int>
{
    public async Task<int> Handle(UpsertCandidateProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await context.CandidateProfiles.FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);
        if (profile is null)
        {
            profile = new CandidateProfile { UserId = request.UserId };
            context.CandidateProfiles.Add(profile);
        }

        profile.ResumeUrl = request.ResumeUrl;
        profile.LinkedInUrl = request.LinkedInUrl;
        profile.Bio = request.Bio;

        await context.SaveChangesAsync(cancellationToken);
        return profile.Id;
    }
}
