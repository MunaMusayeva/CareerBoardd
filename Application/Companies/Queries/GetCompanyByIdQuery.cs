using Application.Common.Models;
using MediatR;

namespace Application.Companies.Queries;

public sealed record GetCompanyByIdQuery(int CompanyId) : IRequest<CompanyDto?>;
