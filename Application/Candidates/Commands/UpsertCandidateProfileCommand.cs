using MediatR;

namespace Application.Candidates.Commands;

public sealed record UpsertCandidateProfileCommand(
    int UserId,
    string? ResumeUrl,
    string? LinkedInUrl,
    string? Bio
) : IRequest<int>;
