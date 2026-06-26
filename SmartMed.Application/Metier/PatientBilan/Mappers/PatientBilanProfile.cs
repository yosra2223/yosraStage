using AutoMapper;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using SmartMed.Domain.Entities.DataMetier;

public class PatientBilanProfile : Profile
{
    public PatientBilanProfile()
    {
        // Entity -> DTO
        CreateMap<GeneralPatientBilan, PatientBilanDto>()
            .ForMember(d => d.DateBilan,
                opt => opt.MapFrom(s =>
                    s.DateBilan.HasValue
                        ? s.DateBilan.Value.ToDateTime(TimeOnly.MinValue)
                        : DateTime.MinValue)) // ou (DateTime?)null si tu veux nullable
            .ForMember(d => d.DocumentPath,
                opt => opt.MapFrom(s => s.DocumentPath));

        // DTO -> Entity
        CreateMap<CreateUpdateBilanDto, GeneralPatientBilan>()
            .ForMember(d => d.DateBilan,
                opt => opt.MapFrom(s => DateOnly.FromDateTime(s.DateBilan)))
            .ForMember(d => d.DocumentPath,
                opt => opt.MapFrom(s => s.DocumentPath));
    }
}
