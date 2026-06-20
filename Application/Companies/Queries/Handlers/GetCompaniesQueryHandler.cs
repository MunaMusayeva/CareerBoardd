using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Companies.Queries.Handlers;

public sealed class GetCompaniesQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetCompaniesQuery, IReadOnlyList<CompanyDto>>
{
    public async Task<IReadOnlyList<CompanyDto>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken)
    {
        return await context.Companies.AsNoTracking().ProjectTo<CompanyDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
    }
}
