using MediatR;

namespace Application.Applications.Commands;

public sealed record ApplyForJobCommand(
    int JobId,
    int CandidateUserId,
    string? CoverLetter,
    string? CvUrl
) : IRequest<int>;
