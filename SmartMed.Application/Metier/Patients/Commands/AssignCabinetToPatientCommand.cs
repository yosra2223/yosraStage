using MediatR;

namespace SmartMed.Application.Metier.Patients.Commands
{
    /// <summary>
    /// Commande pour affecter un cabinet à un patient existant.
    /// </summary>
    public class AssignCabinetToPatientCommand : IRequest<bool>
    {
        /// <summary>
        /// Identifiant du patient concerné.
        /// </summary>
        public int PatientId { get; set; }

        /// <summary>
        /// Identifiant du cabinet à affecter.
        /// </summary>
        public int CabinetId { get; set; }

        public AssignCabinetToPatientCommand(int patientId, int cabinetId)
        {
            PatientId = patientId;
            CabinetId = cabinetId;
        }
    }
}
