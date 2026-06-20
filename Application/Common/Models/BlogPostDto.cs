namespace Application.Common.Models;

public sealed record BlogPostDto(
    int Id,
    string Title,
    string Slug,
    string Content,
    DateTime? PublishedAt
);
