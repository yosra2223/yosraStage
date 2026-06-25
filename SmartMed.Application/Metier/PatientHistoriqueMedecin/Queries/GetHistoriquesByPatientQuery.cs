
using MediatR;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Queries
{
    /// <summary>
    /// Requête pour lister tous les historiques d’un patient.
    /// </summary>
    public record GetHistoriquesByPatientQuery(int IdPatient) : IRequest<IEnumerable<HistoriqueDto>>;
}
