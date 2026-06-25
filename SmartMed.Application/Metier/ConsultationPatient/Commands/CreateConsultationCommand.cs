using MediatR;
using SmartMed.Application.Metier.ConsultationPatient.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Commands
{
    public record CreateConsultationCommand(CreatePatientConsultationDto Consultation) : IRequest<int>;
}
