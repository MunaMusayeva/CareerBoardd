using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Companies.Commands.Handlers;

public sealed class CreateCompanyCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateCompanyCommand, int>
{
    public async Task<int> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = new Company
        {
            OwnerUserId = request.OwnerUserId,
            Name = request.Name,
            Website = request.Website,
            Description = request.Description
        };

        context.Companies.Add(company);
        await context.SaveChangesAsync(cancellationToken);
        return company.Id;
    }
}
