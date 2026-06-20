using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class JobApplication : EntityBase
{
    public int JobId { get; set; }
    public Job Job { get; set; } = default!;

    public int CandidateUserId { get; set; }
    public User CandidateUser { get; set; } = default!;

    public string? CoverLetter { get; set; }
    public string? CvUrl { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
}
