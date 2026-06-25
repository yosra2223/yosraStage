using MediatR;

namespace SmartMed.Application.Metier.Note.Commands
{
    // Ici on précise IRequest<Unit> pour que le handler retourne Unit
    public record DeleteNoteCommand(int Id) : IRequest<Unit>;
}
