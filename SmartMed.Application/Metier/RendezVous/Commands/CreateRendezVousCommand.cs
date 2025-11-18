using MediatR;


namespace SmartMed.Application.Metier.RendezVous.Commands
{
    public record CreateRendezVousCommand(int IdPatient, int IdCabinet, DateTime StartDate, DateTime EndDate, string? Note, int IdConsultation) : IRequest<int>;
}
