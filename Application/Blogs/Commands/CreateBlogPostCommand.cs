using MediatR;

namespace Application.Blogs.Commands;

public sealed record CreateBlogPostCommand(
    int AuthorUserId,
    string Title,
    string Slug,
    string Content
) : IRequest<int>;
