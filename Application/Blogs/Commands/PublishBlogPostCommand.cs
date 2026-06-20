using MediatR;

namespace Application.Blogs.Commands;

public sealed record PublishBlogPostCommand(int BlogPostId) : IRequest<bool>;
