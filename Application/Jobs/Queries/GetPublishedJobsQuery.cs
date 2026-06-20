using Application.Common.Models;
using MediatR;

namespace Application.Jobs.Queries;

public sealed record GetPublishedJobsQuery() : IRequest<IReadOnlyList<JobDto>>;
