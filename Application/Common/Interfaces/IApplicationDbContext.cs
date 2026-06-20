using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<CandidateProfile> CandidateProfiles { get; }
    DbSet<Company> Companies { get; }
    DbSet<Job> Jobs { get; }
    DbSet<JobApplication> JobApplications { get; }
    DbSet<BlogPost> BlogPosts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
