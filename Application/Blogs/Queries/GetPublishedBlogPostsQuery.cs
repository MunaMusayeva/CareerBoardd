using Application.Common.Models;
using MediatR;

namespace Application.Blogs.Queries;

public sealed record GetPublishedBlogPostsQuery() : IRequest<IReadOnlyList<BlogPostDto>>;
