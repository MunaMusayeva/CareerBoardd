using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Jobs.Commands.Handlers;

public sealed class DeleteJobCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteJobCommand, bool>
{
    public async Task<bool> Handle(DeleteJobCommand request, CancellationToken cancellationToken)
    {
        var job = await context.Jobs.FirstOrDefaultAsync(x => x.Id == request.JobId, cancellationToken);
        if (job is null)
        {
            return false;
        }

        context.Jobs.Remove(job);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
