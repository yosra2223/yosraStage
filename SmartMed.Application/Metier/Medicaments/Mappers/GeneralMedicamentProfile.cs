using AutoMapper;
using SmartMed.Application.Metier.Medicaments.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Mappers
{
 
        public class GeneralMedicamentProfile : Profile
        {
            public GeneralMedicamentProfile()
            {
                // Entity -> DTO
                CreateMap<GeneralMedicament, GeneralMedicamentDto>();

                // DTO -> Entity
                CreateMap<CreateUpdateGeneralMedicamentDto, GeneralMedicament>();
            }
        }
    

}
