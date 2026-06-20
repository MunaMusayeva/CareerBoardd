using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Companies.Queries.Handlers;

public sealed class GetCompanyByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetCompanyByIdQuery, CompanyDto?>
{
    public async Task<CompanyDto?> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        return await context.Companies.AsNoTracking().Where(x => x.Id == request.CompanyId).ProjectTo<CompanyDto>(mapper.ConfigurationProvider).FirstOrDefaultAsync(cancellationToken);
    }
}
