using MediatR;
using SmartMed.Application.Metier.PatientDentaire.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Queries
{
    public record GetDentairesByConsultationQuery(int IdConsultation) : IRequest<IEnumerable<DentaireDto>>;
}
