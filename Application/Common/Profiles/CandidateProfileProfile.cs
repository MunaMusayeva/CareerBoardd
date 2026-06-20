using Application.Common.Models;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Profiles;

public sealed class CandidateProfileProfile : Profile
{
    public CandidateProfileProfile()
    {
        CreateMap<CandidateProfile, CandidateProfileDto>();
    }
}
