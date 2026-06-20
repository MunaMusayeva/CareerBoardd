using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Job : EntityBase
{
    public int CompanyId { get; set; }
    public Company Company { get; set; } = default!;

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = default!;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? EmploymentType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Draft;

    public ICollection<JobApplication> Applications { get; set; } = [];
}
