using MediatR;

namespace Application.Jobs.Commands;

public sealed record DeleteJobCommand(int JobId) : IRequest<bool>;
