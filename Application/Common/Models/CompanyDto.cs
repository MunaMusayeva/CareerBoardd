namespace Application.Common.Models;

public sealed record CompanyDto(
    int Id,
    int OwnerUserId,
    string Name,
    string? Website,
    string? Description
);
