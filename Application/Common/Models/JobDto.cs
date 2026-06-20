namespace Application.Common.Models;

public sealed record JobDto(
    int Id,
    string Title,
    string CompanyName,
    string? Location,
    string? EmploymentType,
    string Status
);
