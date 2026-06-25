using MediatR;
using SmartMed.Application.Metier.Note.Commands;
using SmartMed.Application.Metier.Note.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class UpdateNoteHandler : IRequestHandler<UpdateNoteCommand, Unit>
    {
        private readonly INoteService _noteService;

        public UpdateNoteHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<Unit> Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
        {
            await _noteService.UpdateNoteAsync(request);
            return Unit.Value;
        }
    }
}
