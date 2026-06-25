using MediatR;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Note.Queries;
using SmartMed.Application.Metier.Note.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class GetNotesByConsultationHandler : IRequestHandler<GetNotesByConsultationQuery, IEnumerable<NoteDto>>
    {
        private readonly INoteService _noteService;

        public GetNotesByConsultationHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<IEnumerable<NoteDto>> Handle(GetNotesByConsultationQuery request, CancellationToken cancellationToken)
        {
            return await _noteService.GetNotesByConsultationAsync(request.IdConsultation, request.CurrentUserId);
        }
    }
}
