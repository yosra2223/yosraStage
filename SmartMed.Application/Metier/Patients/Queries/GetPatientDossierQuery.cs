using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;

namespace SmartMed.Application.Metier.Patients.Queries
{
    /// <summary>
    /// Requête pour récupérer le dossier complet d’un patient.
    /// </summary>
    public class GetPatientDossierQuery : IRequest<PatientDossierDto>
    {
        /// <summary>
        /// Identifiant du patient concerné.
        /// </summary>
        public int PatientId { get; set; }

        public GetPatientDossierQuery(int patientId)
        {
            PatientId = patientId;
        }
    }
}
