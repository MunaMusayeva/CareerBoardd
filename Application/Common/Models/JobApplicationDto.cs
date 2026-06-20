using Domain.Enums;

namespace Application.Common.Models;

public sealed record JobApplicationDto(
    int Id,
    int JobId,
    int CandidateUserId,
    ApplicationStatus Status,
    DateTime CreatedAt
);
