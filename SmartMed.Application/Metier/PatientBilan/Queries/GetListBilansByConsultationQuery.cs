using MediatR;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Queries
{
    // Query : récupérer tous les bilans d’une consultation
    public record GetListBilansByConsultationQuery(int IdConsultation) : IRequest<IReadOnlyList<PatientBilanDto>>;
}