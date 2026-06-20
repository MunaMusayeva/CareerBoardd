using Application.Common.Models;
using MediatR;

namespace Application.Blogs.Queries;

public sealed record GetBlogPostByIdQuery(int BlogPostId) : IRequest<BlogPostDto?>;
