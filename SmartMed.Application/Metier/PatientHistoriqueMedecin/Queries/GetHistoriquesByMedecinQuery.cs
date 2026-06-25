using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries
{
    /// <summary>
    /// Requête pour lister tous les patients suivis par un médecin.
    /// </summary>
    public record GetHistoriquesByMedecinQuery(int IdMedecin) : IRequest<IEnumerable<HistoriqueDto>>;
}
