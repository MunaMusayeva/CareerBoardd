using Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Application.Blogs.Commands.Handlers;

public sealed class PublishBlogPostCommandHandler(IApplicationDbContext context)
    : IRequestHandler<PublishBlogPostCommand, bool>
{
    public async Task<bool> Handle(PublishBlogPostCommand request, CancellationToken cancellationToken)
    {
        var blogPost = await context.BlogPosts.FirstOrDefaultAsync(x => x.Id == request.BlogPostId, cancellationToken);
        if (blogPost is null)
        {
            return false;
        }

        blogPost.Status = "Published";
        blogPost.PublishedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
