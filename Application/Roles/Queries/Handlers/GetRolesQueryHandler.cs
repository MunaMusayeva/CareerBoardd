using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Roles.Queries.Handlers;

public sealed class GetRolesQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetRolesQuery, IReadOnlyList<RoleDto>>
{
    public async Task<IReadOnlyList<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        return await context.Roles.AsNoTracking().ProjectTo<RoleDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
    }
}
