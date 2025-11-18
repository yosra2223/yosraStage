using MediatR;
using SmartMed.Application.Metier.RendezVous.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.RendezVous.Queries
{
    public record GetRendezVousByCabinetQuery(int IdCabinet) : IRequest<List<RendezVousDto>>;
}
