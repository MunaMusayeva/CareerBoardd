using Application.Common.Models;
using Domain.Entities;
using Domain.Enums;
using AutoMapper;

namespace Application.Common.Profiles;

public sealed class JobProfile : Profile
{
    public JobProfile()
    {
        CreateMap<Job, JobDto>()
            .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.Name))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
