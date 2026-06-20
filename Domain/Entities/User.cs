using Domain.Common;

namespace Domain.Entities;

public class User : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";

    public CandidateProfile? CandidateProfile { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];
}
