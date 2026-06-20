using Application.Common.Interfaces;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Jobs.Commands.Handlers;

public sealed class PublishJobCommandHandler(IApplicationDbContext context) : IRequestHandler<PublishJobCommand, bool>
{
    public async Task<bool> Handle(PublishJobCommand request, CancellationToken cancellationToken)
    {
        var job = await context.Jobs.FirstOrDefaultAsync(x => x.Id == request.JobId, cancellationToken);
        if (job is null)
        {
            return false;
        }

        job.Status = JobStatus.Published;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
