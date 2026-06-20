using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Candidates.Commands.Handlers;

public sealed class DeleteCandidateProfileCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteCandidateProfileCommand, bool>
{
    public async Task<bool> Handle(DeleteCandidateProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await context.CandidateProfiles.FirstOrDefaultAsync(x => x.UserId == request.UserId, cancellationToken);
        if (profile is null) return false;
        context.CandidateProfiles.Remove(profile);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
