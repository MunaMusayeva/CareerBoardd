using MediatR;

namespace Application.Candidates.Commands;

public sealed record DeleteCandidateProfileCommand(int UserId) : IRequest<bool>;
