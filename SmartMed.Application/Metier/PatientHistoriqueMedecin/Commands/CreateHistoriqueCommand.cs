using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands
{
    public record CreateHistoriqueCommand(
    int IdPatient,
    int IdMedecin,
    DateOnly DateDebut,
    DateOnly? DateFin
) : IRequest<int>;

}
