using MediatR;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Note.Queries;
using SmartMed.Application.Metier.Note.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Handlers
{
    public class GetNotesByPatientHandler : IRequestHandler<GetNotesByPatientQuery, IEnumerable<NoteDto>>
    {
        private readonly INoteService _noteService;

        public GetNotesByPatientHandler(INoteService noteService)
        {
            _noteService = noteService;
        }

        public async Task<IEnumerable<NoteDto>> Handle(GetNotesByPatientQuery request, CancellationToken cancellationToken)
        {
            return await _noteService.GetNotesByPatientAsync(request.IdPatient, request.CurrentUserId);
        }
    }
}
