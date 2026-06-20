using Application.Common.Interfaces;
using Application.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Blogs.Queries.Handlers;

public sealed class GetBlogPostByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    : IRequestHandler<GetBlogPostByIdQuery, BlogPostDto?>
{
    public async Task<BlogPostDto?> Handle(GetBlogPostByIdQuery request, CancellationToken cancellationToken)
    {
        return await context.BlogPosts
            .AsNoTracking()
            .Where(x => x.Id == request.BlogPostId)
            .ProjectTo<BlogPostDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
