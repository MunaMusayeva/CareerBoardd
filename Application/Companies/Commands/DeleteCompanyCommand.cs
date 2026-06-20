using MediatR;

namespace Application.Companies.Commands;

public sealed record DeleteCompanyCommand(int CompanyId) : IRequest<bool>;
