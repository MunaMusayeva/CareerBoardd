using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Companies.Commands.Handlers;

public sealed class DeleteCompanyCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteCompanyCommand, bool>
{
    public async Task<bool> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await context.Companies.FirstOrDefaultAsync(x => x.Id == request.CompanyId, cancellationToken);
        if (company is null) return false;
        context.Companies.Remove(company);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
