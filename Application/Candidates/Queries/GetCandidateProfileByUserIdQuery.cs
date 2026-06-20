using Application.Common.Models;
using MediatR;

namespace Application.Candidates.Queries;

public sealed record GetCandidateProfileByUserIdQuery(int UserId) : IRequest<CandidateProfileDto?>;
