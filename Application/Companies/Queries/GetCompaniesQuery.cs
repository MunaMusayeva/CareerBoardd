using Application.Common.Models;
using MediatR;

namespace Application.Companies.Queries;

public sealed record GetCompaniesQuery() : IRequest<IReadOnlyList<CompanyDto>>;
