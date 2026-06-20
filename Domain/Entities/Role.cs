using Domain.Common;

namespace Domain.Entities;

public class Role : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; } = [];
}
