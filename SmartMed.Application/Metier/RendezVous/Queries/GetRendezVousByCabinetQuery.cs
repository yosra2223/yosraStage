using MediatR;
using SmartMed.Application.Metier.RendezVous.DTOs;


namespace SmartMed.Application.Metier.RendezVous.Queries
{
    public record GetRendezVousByCabinetQuery(int IdCabinet) : IRequest<List<RendezVousDto>>;
}
