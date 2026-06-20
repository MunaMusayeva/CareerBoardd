using MediatR;

namespace Application.Blogs.Commands;

public sealed record DeleteBlogPostCommand(int BlogPostId) : IRequest<bool>;
