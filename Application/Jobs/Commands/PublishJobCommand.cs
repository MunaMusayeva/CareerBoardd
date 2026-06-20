using MediatR;

namespace Application.Jobs.Commands;

public sealed record PublishJobCommand(int JobId) : IRequest<bool>;
