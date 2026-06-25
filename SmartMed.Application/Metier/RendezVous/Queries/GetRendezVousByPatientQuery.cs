using MediatR;
using SmartMed.Application.Metier.RendezVous.DTOs;


namespace SmartMed.Application.Metier.RendezVous.Queries
{
    public record GetRendezVousByPatientQuery(int IdPatient) : IRequest<List<RendezVousDto>>;
}
