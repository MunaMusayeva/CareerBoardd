namespace Application.Common.Models;

public sealed record CandidateProfileDto(
    int Id,
    int UserId,
    string? ResumeUrl,
    string? LinkedInUrl,
    string? Bio
);
