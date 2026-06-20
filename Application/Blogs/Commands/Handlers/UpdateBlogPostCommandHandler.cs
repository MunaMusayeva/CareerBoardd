using Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Blogs.Commands.Handlers;

public sealed class UpdateBlogPostCommandHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateBlogPostCommand, bool>
{
    public async Task<bool> Handle(UpdateBlogPostCommand request, CancellationToken cancellationToken)
    {
        var blogPost = await context.BlogPosts.FirstOrDefaultAsync(x => x.Id == request.BlogPostId, cancellationToken);
        if (blogPost is null)
        {
            return false;
        }

        blogPost.AuthorUserId = request.AuthorUserId;
        blogPost.Title = request.Title;
        blogPost.Slug = request.Slug;
        blogPost.Content = request.Content;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
