using Domain.Common;

namespace Domain.Entities;

public class BlogPost : EntityBase
{
    public int AuthorUserId { get; set; }
    public User AuthorUser { get; set; } = default!;

    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
    public DateTime? PublishedAt { get; set; }
}
