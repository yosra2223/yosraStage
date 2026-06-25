using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Metier.Ordonnances.DTOs;
using SmartMed.Application.Metier.Ordonnances.Exceptions;
using SmartMed.Application.Metier.Ordonnances.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;
using SmartMed.Infrastructure.Persistance;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class OrdonnanceService : IOrdonnanceService
    {
        private readonly SmartMedDbContext _context;
        private readonly ILogger<OrdonnanceService> _logger;
        private readonly IdentityContext _dbContext;

        public OrdonnanceService(SmartMedDbContext context, ILogger<OrdonnanceService> logger, IdentityContext dbContext)
        {
            _context = context;
            _logger = logger;
            _dbContext = dbContext;

        }

        public async Task<int> CreateOrdonnanceAsync(OrdonnanceDto dto, CancellationToken ct = default)
        {
            if (!await _context.GeneralPatients.AnyAsync(p => p.Id == dto.IdPatient, ct))
                throw new PatientNotFoundException(dto.IdPatient);

            if (!await _dbContext.Users.AnyAsync(m => m.Id == dto.IdMedecin, ct))
                throw new MedecinNotFoundException(dto.IdMedecin);

            if (dto.IdConsultation.HasValue &&
                !await _context.GeneralPatientConsultations.AnyAsync(c => c.Id == dto.IdConsultation.Value, ct))
                throw new ConsultationNotFoundException(dto.IdConsultation.Value);

            // Règle métier : Document obligatoire si IsPortable
            if (dto.IsPortable && string.IsNullOrWhiteSpace(dto.DocumentPath))
                throw new DocumentMissingException();

            var entity = new GeneralPatientOrdonnance
            {
                IdPatient = dto.IdPatient,
                IdMedecin = dto.IdMedecin,
                IdConsultation = dto.IdConsultation,
                NomPatient = dto.NomPatient,
                NomMedecin = dto.NomMedecin,
                DateOrdonnance = dto.DateOrdonnance,
                Commentaire = dto.Commentaire,
                DocumentPath = dto.DocumentPath,
                IsPortable = dto.IsPortable
            };

            _context.GeneralPatientOrdonnances.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Ordonnance créée avec Id {Id}", entity.Id);
            return entity.Id;
        }

        public async Task<OrdonnanceDto> GetOrdonnanceByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _context.GeneralPatientOrdonnances.FindAsync(new object[] { id }, ct);
            if (entity == null)
                throw new OrdonnanceNotFoundException(id);

            return MapToDto(entity);
        }

        public async Task<List<OrdonnanceDto>> GetOrdonnancesByPatientAsync(int idPatient, CancellationToken ct = default)
        {
            if (!await _context.GeneralPatients.AnyAsync(p => p.Id == idPatient, ct))
                throw new PatientNotFoundException(idPatient);

            return await _context.GeneralPatientOrdonnances
                .Where(o => o.IdPatient == idPatient)
                .Select(o => MapToDto(o))
                .ToListAsync(ct);
        }

        public async Task<List<OrdonnanceDto>> GetOrdonnancesByMedecinAsync(int idMedecin, CancellationToken ct = default)
        {
            if (!await _dbContext.Users.AnyAsync(m => m.Id == idMedecin, ct))
                throw new MedecinNotFoundException(idMedecin);

            return await _context.GeneralPatientOrdonnances
                .Where(o => o.IdMedecin == idMedecin)
                .Select(o => MapToDto(o))
                .ToListAsync(ct);
        }

        public async Task UpdateOrdonnanceAsync(int id, OrdonnanceDto dto, CancellationToken ct = default)
        {
            var entity = await _context.GeneralPatientOrdonnances.FindAsync(new object[] { id }, ct);
            if (entity == null)
                throw new OrdonnanceNotFoundException(id);

            //  Règle métier : Document obligatoire si IsPortable
            if (dto.IsPortable && string.IsNullOrWhiteSpace(dto.DocumentPath))
                throw new DocumentMissingException();

            entity.Commentaire = dto.Commentaire;
            entity.DocumentPath = dto.DocumentPath;
            entity.IsPortable = dto.IsPortable;

            await _context.SaveChangesAsync(ct);
            _logger.LogInformation("Ordonnance {Id} mise à jour.", id);
        }

        public async Task DeleteOrdonnanceAsync(int id, CancellationToken ct = default)
        {
            var entity = await _context.GeneralPatientOrdonnances.FindAsync(new object[] { id }, ct);
            if (entity == null)
                throw new OrdonnanceNotFoundException(id);

            // Fetch and remove related medicaments first
            var medicaments = _context.GeneralPatientOrdonnanceMedicaments.Where(m => m.IdOrdonnance == id);
            if (medicaments.Any())
            {
                _context.GeneralPatientOrdonnanceMedicaments.RemoveRange(medicaments);
            }

            // Ici tu peux choisir : suppression physique ou archivage
            _context.GeneralPatientOrdonnances.Remove(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Ordonnance {Id} supprimée.", id);
        }

        private static OrdonnanceDto MapToDto(GeneralPatientOrdonnance entity)
        {
            return new OrdonnanceDto
            {
                Id = entity.Id,
                IdPatient = entity.IdPatient,
                IdMedecin = entity.IdMedecin,
                IdConsultation = entity.IdConsultation,
                NomPatient = entity.NomPatient,
                NomMedecin = entity.NomMedecin,
                DateOrdonnance = entity.DateOrdonnance,
                Commentaire = entity.Commentaire,
                DocumentPath = entity.DocumentPath,
                IsPortable = entity.IsPortable ?? false
            };
        }
    }
}
