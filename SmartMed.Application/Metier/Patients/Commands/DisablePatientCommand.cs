using MediatR;

namespace SmartMed.Application.Metier.Patients.Commands
{
    /// <summary>
    /// Commande pour désactiver un patient (Enabled = false).
    /// </summary>
    public class DisablePatientCommand : IRequest<bool>
    {
        /// <summary>
        /// Identifiant du patient à désactiver.
        /// </summary>
        public int PatientId { get; set; }

        public DisablePatientCommand(int patientId)
        {
            PatientId = patientId;
        }
    }
}
