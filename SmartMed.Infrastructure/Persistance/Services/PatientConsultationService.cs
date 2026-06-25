using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Metier.ConsultationPatient.Interfaces;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class PatientConsultationService : IPatientConsultationService
    {
        private readonly SmartMedDbContext _context;
        private readonly IdentityContext _dbContextIdentity;
        private readonly ILogger<PatientConsultationService> _logger;

        public PatientConsultationService(
            SmartMedDbContext context,
            IdentityContext dbContextIdentity,
            ILogger<PatientConsultationService> logger)
        {
            _context = context;
            _dbContextIdentity = dbContextIdentity;
            _logger = logger;
        }

        //  Créer une consultation
        public async Task<int> CreateAsync(GeneralPatientConsultation consultation, CancellationToken ct = default)
        {
            _logger.LogInformation("Création consultation patient {PatientId} par médecin {MedecinId}", consultation.IdPatient, consultation.IdMedecin);

            if (!await _context.GeneralPatients.AnyAsync(p => p.Id == consultation.IdPatient, ct))
                throw new PatientNotFoundException(consultation.IdPatient);

            if (!await _dbContextIdentity.Users.AnyAsync(u => u.Id == consultation.IdMedecin, ct))
                throw new UserNotFoundException(consultation.IdMedecin, "Le User spécifié est introuvable.");

            consultation.DateConsultation = consultation.DateConsultation == default
                ? DateOnly.FromDateTime(DateTime.Now)
                : consultation.DateConsultation;

            _context.GeneralPatientConsultations.Add(consultation);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Consultation créée avec Id {ConsultationId}", consultation.Id);
            return consultation.Id;
        }

        //  Lire une consultation
        public async Task<GeneralPatientConsultation> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var consult = await _context.GeneralPatientConsultations.FindAsync(new object[] { id }, ct);
            if (consult == null)
                throw new ConsultationNotFoundException(id);

            return consult;
        }

        //  Lister par patient
        public async Task<List<GeneralPatientConsultation>> GetByPatientAsync(int idPatient, CancellationToken ct = default)
        {
            return await _context.GeneralPatientConsultations
                .Where(c => c.IdPatient == idPatient)
                .OrderByDescending(c => c.DateConsultation)
                .ToListAsync(ct);
        }

        //  Lister par médecin
        public async Task<List<GeneralPatientConsultation>> GetByMedecinAsync(int idMedecin, CancellationToken ct = default)
        {
            return await _context.GeneralPatientConsultations
                .Where(c => c.IdMedecin == idMedecin)
                .OrderByDescending(c => c.DateConsultation)
                .ToListAsync(ct);
        }

        //  Modifier une consultation
        public async Task UpdateAsync(int id, string motif, string conclusion, CancellationToken ct = default)
        {
            var consult = await _context.GeneralPatientConsultations.FindAsync(new object[] { id }, ct);
            if (consult == null)
                throw new ConsultationNotFoundException(id);

            consult.Motif = string.IsNullOrWhiteSpace(motif) ? consult.Motif : motif;
            consult.Conclusion = string.IsNullOrWhiteSpace(conclusion) ? consult.Conclusion : conclusion;

            await _context.SaveChangesAsync(ct);
            _logger.LogInformation("Consultation {ConsultationId} mise à jour", id);
        }

        //  Supprimer une consultation (archivage)
        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var consult = await _context.GeneralPatientConsultations.FindAsync(new object[] { id }, ct);
            if (consult == null)
                throw new ConsultationNotFoundException(id);

            _context.GeneralPatientConsultations.Remove(consult);
            await _context.SaveChangesAsync(ct);

            _logger.LogWarning("Consultation {ConsultationId} supprimée", id);
        }
    }
}
