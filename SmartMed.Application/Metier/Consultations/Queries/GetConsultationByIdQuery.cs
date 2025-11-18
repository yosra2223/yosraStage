using MediatR;
using SmartMed.Application.Metier.Consultations.DTOs;

namespace SmartMed.Application.Metier.Consultations.Queries
{
    /// <summary>
    /// Requête pour récupérer une consultation par son identifiant.
    /// </summary>
    public class GetConsultationByIdQuery : IRequest<GeneralConsultationDto?>
    {
        public int Id { get; }

        public GetConsultationByIdQuery(int id)
        {
            Id = id;
        }
    }
}
