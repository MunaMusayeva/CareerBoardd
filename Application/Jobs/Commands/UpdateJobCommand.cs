using MediatR;

namespace Application.Jobs.Commands;

public sealed record UpdateJobCommand(
    int JobId,
    int CompanyId,
    string Title,
    string Description,
    string? Location,
    string? EmploymentType,
    decimal? SalaryMin,
    decimal? SalaryMax
) : IRequest<bool>;
