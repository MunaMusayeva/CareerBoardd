using Domain.Common;

namespace Domain.Entities;

public class Company : EntityBase
{
    public int OwnerUserId { get; set; }
    public User OwnerUser { get; set; } = default!;

    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? Description { get; set; }

    public ICollection<Job> Jobs { get; set; } = [];
}
