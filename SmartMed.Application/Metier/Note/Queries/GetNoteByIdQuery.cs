using MediatR;
using SmartMed.Application.Metier.Note.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Queries
{
    public record GetNoteByIdQuery(int Id, int CurrentUserId) : IRequest<NoteDto>;
}
