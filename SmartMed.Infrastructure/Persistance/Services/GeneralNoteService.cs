using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Note.Commands;
using SmartMed.Application.Metier.Note.DTOs;
using SmartMed.Application.Metier.Note.Exceptions;
using SmartMed.Application.Metier.Note.Interfaces;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;
using System.Threading;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class GeneralNoteService : INoteService
    {
        private readonly SmartMedDbContext _context;
        private readonly IdentityContext _dbContext;

        public GeneralNoteService(SmartMedDbContext context, IdentityContext dbContext)
        {
            _context = context;
            _dbContext = dbContext;
        }

        //  Créer une note
        public async Task<int> CreateNoteAsync(CreateNoteCommand command)
        {
            var UserExists = await _dbContext.Users.AnyAsync(u => u.Id == command.IdUser);
            if (!UserExists)
                throw new UserNotFoundException(command.IdUser, "Le User spécifié est introuvable.");


            //  Vérification patient
            if (command.IdPatient.HasValue)
            {
                var patientExists = await _context.GeneralPatients
                    .AnyAsync(p => p.Id == command.IdPatient.Value);

                if (!patientExists)
                    throw new PatientNotFoundException(command.IdPatient.Value);
            }

            // Vérification consultation
            if (command.IdConsultation.HasValue)
            {
                var consultationExists = await _context.GeneralConsultations
                    .AnyAsync(c => c.Id == command.IdConsultation.Value);

                if (!consultationExists)
                    throw new ConsultationNotFoundException(command.IdConsultation.Value);
            }

            // Création de la note
            var note = new GeneralNote
            {
                Title = command.Title,
                Note = command.Note,
                IdType = command.IdType
            };

            _context.GeneralNotes.Add(note);
            await _context.SaveChangesAsync();

            // Affectation automatique à l’utilisateur
            var affectationUser = new AffectationNoteUser
            {
                IdNote = note.Id,
                IdUser = command.IdUser,
                CreationDate = DateTime.Now
            };
            _context.AffectationNoteUsers.Add(affectationUser);

            // Si lié à un patient
            if (command.IdPatient.HasValue)
            {
                var affectationPatient = new AffectationNotePatient
                {
                    IdNote = note.Id,
                    IdPatient = command.IdPatient.Value,
                    CreationDate = DateTime.Now
                };
                _context.AffectationNotePatients.Add(affectationPatient);
            }

            // Si lié à une consultation
            if (command.IdConsultation.HasValue)
            {
                var affectationConsultation = new AffectationNoteConsultation
                {
                    IdNote = note.Id,
                    IdConsultation = command.IdConsultation.Value,
                    CreationDate = DateTime.Now
                };
                _context.AffectationNoteConsultations.Add(affectationConsultation);
            }

            await _context.SaveChangesAsync();

            return note.Id;
        }

        // Lire une note par Id
        public async Task<NoteDto> GetNoteByIdAsync(int id, int currentUserId)
        {
            var note = await _context.GeneralNotes
                .Include(n => n.IdTypeNavigation)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (note == null)
                throw new NoteNotFoundException(id);

            return MapToDto(note);
        }

        // Lister les notes d’un utilisateur
        public async Task<IEnumerable<NoteDto>> GetNotesByUserAsync(int idUser, int currentUserId)
        {
            var notes = await _context.AffectationNoteUsers
                .Where(a => a.IdUser == idUser)
                .Include(a => a.IdNoteNavigation)
                .ThenInclude(n => n.IdTypeNavigation)
                .Select(a => a.IdNoteNavigation)
                .ToListAsync();

            return notes.Select(MapToDto);
        }

        // Lister les notes d’un patient
        public async Task<IEnumerable<NoteDto>> GetNotesByPatientAsync(int idPatient, int currentUserId)
        {
            var notes = await _context.AffectationNotePatients
                .Where(a => a.IdPatient == idPatient)
                .Include(a => a.IdNoteNavigation)
                .ThenInclude(n => n.IdTypeNavigation)
                .Select(a => a.IdNoteNavigation)
                .ToListAsync();

            return notes.Select(MapToDto);
        }

        // Lister les notes d’une consultation
        public async Task<IEnumerable<NoteDto>> GetNotesByConsultationAsync(int idConsultation, int currentUserId)
        {
            var notes = await _context.AffectationNoteConsultations
                .Where(a => a.IdConsultation == idConsultation)
                .Include(a => a.IdNoteNavigation)
                .ThenInclude(n => n.IdTypeNavigation)
                .Select(a => a.IdNoteNavigation)
                .ToListAsync();

            return notes.Select(MapToDto);
        }

        // Lister les notes par type
        public async Task<IEnumerable<NoteDto>> GetNotesByTypeAsync(int idType, int currentUserId)
        {
            var notes = await _context.GeneralNotes
                .Where(n => n.IdType == idType)
                .Include(n => n.IdTypeNavigation)
                .ToListAsync();

            return notes.Select(MapToDto);
        }

        // Modifier une note
        public async Task UpdateNoteAsync(UpdateNoteCommand command)
        {
            var note = await _context.GeneralNotes.FindAsync(command.Id);
            if (note == null)
                throw new NoteNotFoundException(command.Id);

            note.Title = command.Title;
            note.Note = command.Note;

            await _context.SaveChangesAsync();
        }

        // Supprimer une note
        public async Task DeleteNoteAsync(int id)
        {
            var note = await _context.GeneralNotes.FindAsync(id);
            if (note == null)
                throw new NoteNotFoundException(id);

            var affectationUsers = _context.AffectationNoteUsers.Where(a => a.IdNote == id);
            _context.AffectationNoteUsers.RemoveRange(affectationUsers);

            var affectationPatients = _context.AffectationNotePatients.Where(a => a.IdNote == id);
            _context.AffectationNotePatients.RemoveRange(affectationPatients);

            var affectationConsultations = _context.AffectationNoteConsultations.Where(a => a.IdNote == id);
            _context.AffectationNoteConsultations.RemoveRange(affectationConsultations);

            _context.GeneralNotes.Remove(note);
            await _context.SaveChangesAsync();
        }

        // Helper : mapping vers DTO
        private NoteDto MapToDto(GeneralNote note) => new NoteDto
        {
            Id = note.Id,
            Title = note.Title,
            Note = note.Note,
            IdType = note.IdType,
            TypeName = note.IdTypeNavigation.Type
        };
    }
}
