using MediatR;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Note.Queries;
using SmartMed.Application.Metier.Note.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class GetNotesByUserHandler : IRequestHandler<GetNotesByUserQuery, IEnumerable<NoteDto>>
    {
        private readonly INoteService _noteService;

        public GetNotesByUserHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<IEnumerable<NoteDto>> Handle(GetNotesByUserQuery request, CancellationToken cancellationToken)
        {
            return await _noteService.GetNotesByUserAsync(request.IdUser, request.CurrentUserId);
        }
    }
}
