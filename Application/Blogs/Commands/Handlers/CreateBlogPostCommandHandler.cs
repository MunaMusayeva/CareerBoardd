using Application.Common.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Blogs.Commands.Handlers;

public sealed class CreateBlogPostCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateBlogPostCommand, int>
{
    public async Task<int> Handle(CreateBlogPostCommand request, CancellationToken cancellationToken)
    {
        var blogPost = new BlogPost
        {
            AuthorUserId = request.AuthorUserId,
            Title = request.Title,
            Slug = request.Slug,
            Content = request.Content,
            Status = "Draft"
        };

        context.BlogPosts.Add(blogPost);
        await context.SaveChangesAsync(cancellationToken);

        return blogPost.Id;
    }
}
