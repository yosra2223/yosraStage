using SmartMed.Application.Metier.Note.Commands;
using SmartMed.Application.Metier.Note.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Note.Interfaces
{
    public interface INoteService
    {
        Task<int> CreateNoteAsync(CreateNoteCommand command);
        Task<NoteDto> GetNoteByIdAsync(int id, int currentUserId);
        Task<IEnumerable<NoteDto>> GetNotesByUserAsync(int idUser, int currentUserId);
        Task<IEnumerable<NoteDto>> GetNotesByPatientAsync(int idPatient, int currentUserId);
        Task<IEnumerable<NoteDto>> GetNotesByConsultationAsync(int idConsultation, int currentUserId);
        Task<IEnumerable<NoteDto>> GetNotesByTypeAsync(int idType, int currentUserId);
        Task UpdateNoteAsync(UpdateNoteCommand command);
        Task DeleteNoteAsync(int id);
    }
}
