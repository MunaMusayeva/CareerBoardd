using MediatR;

namespace Application.Jobs.Commands;

public sealed record CreateJobCommand(
    int CompanyId,
    int CreatedByUserId,
    string Title,
    string Description,
    string? Location,
    string? EmploymentType,
    decimal? SalaryMin,
    decimal? SalaryMax
) : IRequest<int>;
