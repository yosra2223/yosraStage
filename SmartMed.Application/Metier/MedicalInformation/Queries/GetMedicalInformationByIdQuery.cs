using MediatR;
using SmartMed.Application.Metier.MedicalInformation.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Queries
{

        /// <summary>
        /// Query pour récupérer une information médicale par son Id.
        /// </summary>
        public record GetMedicalInformationByIdQuery(int Id) : IRequest<MedicalInformationDto?>;
    

}
