using Application.Common.Models;
using MediatR;

namespace Application.Roles.Queries;

public sealed record GetRolesQuery() : IRequest<IReadOnlyList<RoleDto>>;
