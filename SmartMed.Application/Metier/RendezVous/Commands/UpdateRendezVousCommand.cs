using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.RendezVous.Commands
{
    public record UpdateRendezVousCommand(int Id, DateTime StartDate, DateTime EndDate, string? Note, bool Closed) : IRequest<bool>;
}
