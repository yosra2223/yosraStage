using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Queries
{
    public class GetAllergiesByPatientQuery : IRequest<List<PatientAllergieDto>>
    {
        public int PatientId { get; }

        public GetAllergiesByPatientQuery(int patientId)
        {
            PatientId = patientId;
        }
    }
}
