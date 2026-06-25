using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.PatientDocument.DTOs;
using SmartMed.Application.Metier.PatientDocument.Exceptions;
using SmartMed.Application.Metier.PatientDocument.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;

namespace SmartMed.Infrastructure.Services.Metier
{
    public class PatientDocumentService : IPatientDocument
    {
        private readonly SmartMedDbContext _context;
        private readonly IdentityContext _identityContext;

        public PatientDocumentService(
            SmartMedDbContext context,
            IdentityContext identityContext)
        {
            _context = context;
            _identityContext = identityContext;
        }

        // ================= CREATE =================
        public async Task<int> CreateAsync(PatientDocumentDto dto)
        {
            if (!await _context.GeneralPatients.AnyAsync(p => p.Id == dto.IdPatient))
                throw new PatientDocumentNotFoundException($"Patient {dto.IdPatient} introuvable");

            if (dto.IdConsultation.HasValue &&
                !await _context.GeneralPatientConsultations.AnyAsync(c => c.Id == dto.IdConsultation))
                throw new PatientDocumentNotFoundException($"Consultation {dto.IdConsultation} introuvable");

            if (dto.IdMedecin.HasValue &&
                !await _identityContext.Users.AnyAsync(u => u.Id == dto.IdMedecin))
                throw new PatientDocumentNotFoundException($"Médecin {dto.IdMedecin} introuvable");

            var entity = new GeneralPatientDocument
            {
                IdPatient = dto.IdPatient,
                IdConsultation = dto.IdConsultation,
                IdMedecin = dto.IdMedecin,
                NomPatient = dto.NomPatient,
                NomMedecin = dto.NomMedecin,
                NomCabinet = dto.NomCabinet,
                TypeDocument = dto.TypeDocument,
                Description = dto.Description,
                LienFichier = dto.LienFichier,
                IsPortable = dto.IsPortable,
                DateDocument = dto.DateDocument.HasValue
                    ? DateOnly.FromDateTime(dto.DateDocument.Value)
                    : null
            };

            _context.GeneralPatientDocuments.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        // ================= UPDATE =================
        public async Task UpdateAsync(int id, PatientDocumentDto dto)
        {
            var entity = await _context.GeneralPatientDocuments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (entity == null)
                throw new PatientDocumentNotFoundException($"Document {id} introuvable");

            entity.TypeDocument = dto.TypeDocument;
            entity.Description = dto.Description;
            entity.LienFichier = dto.LienFichier;
            entity.IsPortable = dto.IsPortable;
            entity.DateDocument = dto.DateDocument.HasValue
                ? DateOnly.FromDateTime(dto.DateDocument.Value)
                : null;

            await _context.SaveChangesAsync();
        }

        // ================= DELETE =================
        public async Task DeleteAsync(int id)
        {
            var entity = await _context.GeneralPatientDocuments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (entity == null)
                throw new PatientDocumentNotFoundException($"Document {id} introuvable");

            _context.GeneralPatientDocuments.Remove(entity);
            await _context.SaveChangesAsync();
        }

        // ================= GET BY ID =================
        public async Task<PatientDocumentDto> GetByIdAsync(int id)
        {
            var entity = await _context.GeneralPatientDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (entity == null)
                throw new PatientDocumentNotFoundException($"Document {id} introuvable");

            return MapToDto(entity);
        }

        // ================= LIST =================
        public async Task<List<PatientDocumentDto>> GetByPatientAsync(int idPatient)
        {
            var entities = await _context.GeneralPatientDocuments
                .AsNoTracking()
                .Where(d => d.IdPatient == idPatient)
                .ToListAsync();

            return entities.Select(MapToDto).ToList();
        }

        public async Task<List<PatientDocumentDto>> GetByConsultationAsync(int idConsultation)
        {
            var entities = await _context.GeneralPatientDocuments
                .AsNoTracking()
                .Where(d => d.IdConsultation == idConsultation)
                .ToListAsync();

            return entities.Select(MapToDto).ToList();
        }

        public async Task<List<PatientDocumentDto>> GetByMedecinAsync(int idMedecin)
        {
            var entities = await _context.GeneralPatientDocuments
                .AsNoTracking()
                .Where(d => d.IdMedecin == idMedecin)
                .ToListAsync();

            return entities.Select(MapToDto).ToList();
        }

        // ================= MAPPER =================
        private static PatientDocumentDto MapToDto(GeneralPatientDocument entity)
        {
            return new PatientDocumentDto
            {
                Id = entity.Id,
                IdPatient = entity.IdPatient,
                IdConsultation = entity.IdConsultation,
                IdMedecin = entity.IdMedecin,

                NomPatient = entity.NomPatient,
                NomMedecin = entity.NomMedecin,
                NomCabinet = entity.NomCabinet,

                TypeDocument = entity.TypeDocument,
                Description = entity.Description,
                LienFichier = entity.LienFichier,
                IsPortable = entity.IsPortable ?? false,

                DateDocument = entity.DateDocument.HasValue
                    ? entity.DateDocument.Value.ToDateTime(TimeOnly.MinValue)
                    : null
            };
        }
    }
}
