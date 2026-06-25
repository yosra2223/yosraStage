using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries
{
    /// <summary>
    /// Requête pour récupérer un historique par son Id.
    /// </summary>
    public record GetHistoriqueByIdQuery(int Id) : IRequest<HistoriqueDto>;
}