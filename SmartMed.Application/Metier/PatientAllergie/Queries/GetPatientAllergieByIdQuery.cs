using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Queries
{
    public class GetPatientAllergieByIdQuery : IRequest<PatientAllergieDto>
    {
        public int PatientAllergieId { get; set; }

        public GetPatientAllergieByIdQuery(int id)
        {
            PatientAllergieId = id;
        }
    }
}
