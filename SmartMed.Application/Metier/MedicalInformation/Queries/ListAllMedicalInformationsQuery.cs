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
        /// Query pour lister toutes les informations médicales disponibles.
        /// </summary>
        public record ListAllMedicalInformationsQuery() : IRequest<IReadOnlyList<MedicalInformationDto>>;
    

}
