using MediatR;

namespace SmartMed.Application.Metier.Note.Commands
{
    public record CreateNoteCommand(
        string Title,
        string Note,
        int IdType,
        int IdUser,
        int? IdPatient = null,
        int? IdConsultation = null
    ) : IRequest<int>;
}
