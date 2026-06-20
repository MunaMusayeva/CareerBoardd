using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Blogs.Commands.Handlers;

public sealed class DeleteBlogPostCommandHandler(IApplicationDbContext context)
    : IRequestHandler<DeleteBlogPostCommand, bool>
{
    public async Task<bool> Handle(DeleteBlogPostCommand request, CancellationToken cancellationToken)
    {
        var blogPost = await context.BlogPosts.FirstOrDefaultAsync(x => x.Id == request.BlogPostId, cancellationToken);
        if (blogPost is null)
        {
            return false;
        }

        context.BlogPosts.Remove(blogPost);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
