using MediatR;
using SmartMed.Application.Metier.Ordonnances.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Ordonnances.Commands
{
    public record CreateOrdonnanceCommand(OrdonnanceDto Ordonnance) : IRequest<int>;
}
