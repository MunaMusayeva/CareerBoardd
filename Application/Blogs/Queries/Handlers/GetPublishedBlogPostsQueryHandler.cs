using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Blogs.Queries.Handlers;

public sealed class GetPublishedBlogPostsQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetPublishedBlogPostsQuery, IReadOnlyList<BlogPostDto>>
{
    public async Task<IReadOnlyList<BlogPostDto>> Handle(GetPublishedBlogPostsQuery request, CancellationToken cancellationToken)
    {
        return await context.BlogPosts
            .AsNoTracking()
            .Where(x => x.Status == "Published")
            .OrderByDescending(x => x.PublishedAt)
            .ProjectTo<BlogPostDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}
