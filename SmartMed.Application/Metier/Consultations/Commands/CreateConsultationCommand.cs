using MediatR;

namespace SmartMed.Application.Metier.Consultations.Commands
{
    /// <summary>
    /// Commande pour créer une nouvelle consultation.
    /// </summary>
    public class CreateConsultationCommand : IRequest<int>
    {
        public int IdPatient { get; set; }
        public int Doctor { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Closed { get; set; }
        public string? Result { get; set; }
        public int RestDays { get; set; }
        public string? Description { get; set; }
    }
}
