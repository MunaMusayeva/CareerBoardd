using MediatR;

namespace Application.Companies.Commands;

public sealed record UpdateCompanyCommand(
    int CompanyId,
    int OwnerUserId,
    string Name,
    string? Website,
    string? Description
) : IRequest<bool>;
