using MediatR;
using Application.Common.Models;

namespace Application.Applications.Queries;

public sealed record GetApplicationsQuery() : IRequest<IReadOnlyList<JobApplicationDto>>;
