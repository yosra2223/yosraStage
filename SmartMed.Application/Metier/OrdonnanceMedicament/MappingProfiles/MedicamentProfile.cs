using AutoMapper;
using SmartMed.Application.Metier.OrdonnanceMedicament.DTOs;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.MappingProfiles
{
    public class MedicamentProfile : Profile
    {
        public MedicamentProfile()
        {
            // Mapping entité -> DTO de sortie
            CreateMap<GeneralPatientOrdonnanceMedicament, MedicamentResponseDto>();

            // Mapping DTO de création -> entité
            CreateMap<CreateMedicamentDto, GeneralPatientOrdonnanceMedicament>();

            // Mapping DTO de mise à jour -> entité
            CreateMap<UpdateMedicamentDto, GeneralPatientOrdonnanceMedicament>();
        }
    }
}
