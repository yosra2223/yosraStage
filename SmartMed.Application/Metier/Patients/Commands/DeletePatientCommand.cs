using MediatR;

namespace SmartMed.Application.Metier.Patients.Commands
{
    /// <summary>
    /// Commande pour supprimer un patient par son identifiant.
    /// </summary>
    public class DeletePatientCommand : IRequest<bool>
    {
        /// <summary>
        /// Identifiant du patient à supprimer.
        /// </summary>
        public int Id { get; set; }

        public DeletePatientCommand(int id)
        {
            Id = id;
        }
    }
}
