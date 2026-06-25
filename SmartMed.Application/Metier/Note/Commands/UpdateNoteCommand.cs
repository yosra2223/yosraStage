using MediatR;

namespace SmartMed.Application.Metier.Note.Commands
{
    // Ici on précise IRequest<Unit> car le handler retourne Unit
    public record UpdateNoteCommand(int Id, string Title, string Note) : IRequest<Unit>;
}
