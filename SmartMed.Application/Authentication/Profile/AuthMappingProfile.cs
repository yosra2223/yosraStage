using AutoMapper;
using SmartMed.Application.Authentication.DTOs;
using SmartMed.Domain.Entities.DataIdentity.Users;

public class AuthMappingProfile : Profile
{
    public AuthMappingProfile()
    {
        CreateMap<ApplicationUser, LoginResponseDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role != null ? src.Role.Name : "Inconnu"));

        CreateMap<ApplicationUser, GeneralUserDto>();
    }
}
