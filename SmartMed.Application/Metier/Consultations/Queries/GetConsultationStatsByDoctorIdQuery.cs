using MediatR;
using SmartMed.Application.Metier.Consultations.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Consultations.Queries
{
    public class GetConsultationStatsByDoctorIdQuery : IRequest<ConsultationStatsDto>
    {
        public int DoctorId { get; }

        public GetConsultationStatsByDoctorIdQuery(int doctorId)
        {
            DoctorId = doctorId;
        }
    }

}
