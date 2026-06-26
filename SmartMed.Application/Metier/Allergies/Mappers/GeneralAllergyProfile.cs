using AutoMapper;
using SmartMed.Application.Metier.Allergies.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Mappers
{
   
        public class GeneralAllergyProfile : Profile
        {
            public GeneralAllergyProfile()
            {
                // Entity -> DTO
                CreateMap<GeneralAllergy, GeneralAllergyDto>();

                // DTO -> Entity
                CreateMap<CreateUpdateGeneralAllergyDto, GeneralAllergy>();
            }
        }
    

}
