using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Applications.Commands.Handlers;

public sealed class ApplyForJobCommandHandler(IApplicationDbContext context)
    : IRequestHandler<ApplyForJobCommand, int>
{
    public async Task<int> Handle(ApplyForJobCommand request, CancellationToken cancellationToken)
    {
        var application = new JobApplication
        {
            JobId = request.JobId,
            CandidateUserId = request.CandidateUserId,
            CoverLetter = request.CoverLetter,
            CvUrl = request.CvUrl,
            Status = ApplicationStatus.Pending
        };

        context.JobApplications.Add(application);
        await context.SaveChangesAsync(cancellationToken);

        return application.Id;
    }
}
