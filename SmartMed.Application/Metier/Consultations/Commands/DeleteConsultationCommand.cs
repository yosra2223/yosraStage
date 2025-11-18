using MediatR;

namespace SmartMed.Application.Metier.Consultations.Commands
{
    /// <summary>
    /// Commande pour supprimer une consultation existante.
    /// </summary>
    public class DeleteConsultationCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeleteConsultationCommand(int id)
        {
            Id = id;
        }
    }
}
