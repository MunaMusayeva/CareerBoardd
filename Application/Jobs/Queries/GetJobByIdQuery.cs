using Application.Common.Models;
using MediatR;

namespace Application.Jobs.Queries;

public sealed record GetJobByIdQuery(int JobId) : IRequest<JobDto?>;
