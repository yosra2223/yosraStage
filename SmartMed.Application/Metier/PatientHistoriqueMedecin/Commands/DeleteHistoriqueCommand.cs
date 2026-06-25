using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands
{
    public record DeleteHistoriqueCommand(int Id) : IRequest<Unit>;
}