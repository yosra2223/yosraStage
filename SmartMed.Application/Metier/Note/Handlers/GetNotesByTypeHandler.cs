using MediatR;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Note.Queries;
using SmartMed.Application.Metier.Note.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class GetNotesByTypeHandler : IRequestHandler<GetNotesByTypeQuery, IEnumerable<NoteDto>>
    {
        private readonly INoteService _noteService;

        public GetNotesByTypeHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<IEnumerable<NoteDto>> Handle(GetNotesByTypeQuery request, CancellationToken cancellationToken)
        {
            return await _noteService.GetNotesByTypeAsync(request.IdType, request.CurrentUserId);
        }
    }
}
