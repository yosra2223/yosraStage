using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Metier.PatientCertificat.Exceptions;
using SmartMed.Application.Metier.PatientCertificat.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.ContextChat;
using SmartMed.Infrastructure.Identity.Contexts;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class PatientCertificatService : IPatientCertificatService
    {
        private readonly SmartMedDbContext _context;

        public PatientCertificatService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<long> CreateAsync(GeneralPatientCertificat certificat)
        {
            try
            {
                _context.Add(certificat);
                await _context.SaveChangesAsync();
                return certificat.Id;
            }
            catch (Exception ex)
            {
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.DatabaseError,
                    $"Erreur lors de la création du certificat : {ex.Message}"
                );
            }
        }

        public async Task<GeneralPatientCertificat?> GetByIdAsync(long id)
        {
            var certificat = await _context.GeneralPatientCertificats.FindAsync(id);
            if (certificat == null)
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.NotFound,
                    $"Certificat {id} introuvable."
                );
            return certificat;
        }

        public async Task<IEnumerable<GeneralPatientCertificat>> GetByPatientAsync(int idPatient) =>
            await _context.GeneralPatientCertificats
                .Where(c => c.IdPatient == idPatient)
                .ToListAsync();

        public async Task<IEnumerable<GeneralPatientCertificat>> GetByMedecinAsync(int idMedecin) =>
            await _context.GeneralPatientCertificats
                .Where(c => c.IdMedecin == idMedecin)
                .ToListAsync();

        public async Task UpdateAsync(GeneralPatientCertificat certificat)
        {
            try
            {
                _context.Update(certificat);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.DatabaseError,
                    $"Erreur lors de la mise à jour du certificat : {ex.Message}"
                );
            }
        }

        public async Task DeleteAsync(GeneralPatientCertificat certificat)
        {
            try
            {
                _context.Remove(certificat);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new PatientCertificatException(
                    PatientCertificatErrorCode.DatabaseError,
                    $"Erreur lors de la suppression du certificat : {ex.Message}"
                );
            }
        }
    }
}
