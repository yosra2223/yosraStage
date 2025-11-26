using MediatR;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Note.Queries;
using SmartMed.Application.Metier.Note.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class GetNoteByIdHandler : IRequestHandler<GetNoteByIdQuery, NoteDto>
    {
        private readonly INoteService _noteService;

        public GetNoteByIdHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<NoteDto> Handle(GetNoteByIdQuery request, CancellationToken cancellationToken)
        {
            return await _noteService.GetNoteByIdAsync(request.Id, request.CurrentUserId);
        }
    }
}
