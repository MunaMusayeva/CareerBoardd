using Domain.Common;

namespace Domain.Entities;

public class CandidateProfile : EntityBase
{
    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public string? ResumeUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? Bio { get; set; }
}
