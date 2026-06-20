using Application.Common.Models;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Profiles;

public sealed class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        CreateMap<Company, CompanyDto>();
    }
}
