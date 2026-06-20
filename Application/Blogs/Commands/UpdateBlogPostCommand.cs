using MediatR;

namespace Application.Blogs.Commands;

public sealed record UpdateBlogPostCommand(
    int BlogPostId,
    int AuthorUserId,
    string Title,
    string Slug,
    string Content
) : IRequest<bool>;
