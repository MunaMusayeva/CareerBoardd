using Application.Common.Models;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Profiles;

public sealed class BlogProfile : Profile
{
    public BlogProfile()
    {
        CreateMap<BlogPost, BlogPostDto>();
    }
}
