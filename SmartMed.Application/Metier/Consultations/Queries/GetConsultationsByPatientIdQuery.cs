using MediatR;
using SmartMed.Application.Metier.Consultations.DTOs;

namespace SmartMed.Application.Metier.Consultations.Queries
{
    /// <summary>
    /// Requête pour récupérer toutes les consultations d’un patient donné.
    /// </summary>
    public class GetConsultationsByPatientIdQuery : IRequest<List<GeneralConsultationDto>>
    {
        public int PatientId { get; }

        public GetConsultationsByPatientIdQuery(int patientId)
        {
            PatientId = patientId;
        }
    }
}
