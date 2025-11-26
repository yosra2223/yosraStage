using MediatR;
using SmartMed.Application.Metier.Note.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Queries
{
    // Lister les notes d’une consultation
    public record GetNotesByConsultationQuery(int IdConsultation, int CurrentUserId) : IRequest<IEnumerable<NoteDto>>;
}
