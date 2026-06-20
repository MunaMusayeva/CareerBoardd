using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Companies.Commands.Handlers;

public sealed class UpdateCompanyCommandHandler(IApplicationDbContext context) : IRequestHandler<UpdateCompanyCommand, bool>
{
    public async Task<bool> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await context.Companies.FirstOrDefaultAsync(x => x.Id == request.CompanyId, cancellationToken);
        if (company is null) return false;
        company.OwnerUserId = request.OwnerUserId;
        company.Name = request.Name;
        company.Website = request.Website;
        company.Description = request.Description;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
