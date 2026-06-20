using Application.Common.Models;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Profiles;

public sealed class RoleProfile : Profile
{
    public RoleProfile()
    {
        CreateMap<Role, RoleDto>();
    }
}
