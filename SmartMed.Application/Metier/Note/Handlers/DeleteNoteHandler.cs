using MediatR;
using SmartMed.Application.Metier.Note.Commands;
using SmartMed.Application.Metier.Note.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class DeleteNoteHandler : IRequestHandler<DeleteNoteCommand, Unit>
    {
        private readonly INoteService _noteService;

        public DeleteNoteHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<Unit> Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
        {
            await _noteService.DeleteNoteAsync(request.Id);
            return Unit.Value;
        }
    }
}
