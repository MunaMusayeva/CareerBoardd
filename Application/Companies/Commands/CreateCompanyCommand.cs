using MediatR;

namespace Application.Companies.Commands;

public sealed record CreateCompanyCommand(
    int OwnerUserId,
    string Name,
    string? Website,
    string? Description
) : IRequest<int>;
