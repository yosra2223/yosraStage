using AutoMapper;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapping simple : entité → DTO
            CreateMap<GeneralPatientAllergie, PatientAllergieDto>();

            // Si vous avez besoin d’un mapping inverse :
            CreateMap<PatientAllergieDto, GeneralPatientAllergie>();
        }
    }
}
