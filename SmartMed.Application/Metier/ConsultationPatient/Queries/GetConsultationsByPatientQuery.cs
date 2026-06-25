using MediatR;
using SmartMed.Application.Metier.ConsultationPatient.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Queries
{
    public record GetConsultationsByPatientQuery(int IdPatient) : IRequest<List<ConsultationPatientDto>>;
}
