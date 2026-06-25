using MediatR;
using SmartMed.Application.Metier.Note.Commands;
using SmartMed.Application.Metier.Note.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class CreateNoteHandler : IRequestHandler<CreateNoteCommand, int>
    {
        private readonly INoteService _noteService;

        public CreateNoteHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<int> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
        {
            return await _noteService.CreateNoteAsync(request);
        }
    }
}
