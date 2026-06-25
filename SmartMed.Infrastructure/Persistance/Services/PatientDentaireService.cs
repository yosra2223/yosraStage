using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMed.Application.Metier.PatientDentaire.Exceptions;
using SmartMed.Application.Metier.PatientDentaire.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class PatientDentaireService : IPatientDentaireService
    {
        private readonly SmartMedDbContext _context;
        private readonly IdentityContext _dbContext;

 
        public PatientDentaireService(SmartMedDbContext context, IdentityContext dbContext)
        {
            _context = context;
            _dbContext = dbContext;

        }

        public async Task<long> CreateAsync(GeneralPatientDentaire acte)
        {
            // ✅ Vérifier existence du patient
            var patientExists = await _context.GeneralPatients
                .AnyAsync(p => p.Id == acte.IdPatient);
            if (!patientExists)
                throw new PatientDentaireException(PatientDentaireErrorCode.ValidationError,
                    $"Le patient {acte.IdPatient} n’existe pas dans la base.");

            // ✅ Vérifier existence de la consultation
            var consultationExists = await _context.GeneralPatientConsultations
                .AnyAsync(c => c.Id == acte.IdConsultation);
            if (!consultationExists)
                throw new PatientDentaireException(PatientDentaireErrorCode.ValidationError,
                    $"La consultation {acte.IdConsultation} n’existe pas dans la base.");

            // ✅ Vérifier existence du médecin
            var medecinExists = await _dbContext.Users
                .AnyAsync(m => m.Id == acte.IdMedecin);
            if (!medecinExists)
                throw new PatientDentaireException(PatientDentaireErrorCode.ValidationError,
                    $"Le médecin {acte.IdMedecin} n’existe pas dans la base.");

            try
            {
                _context.Add(acte);
                await _context.SaveChangesAsync();
                return acte.Id;
            }
            catch (Exception ex)
            {
                throw new PatientDentaireException(PatientDentaireErrorCode.DatabaseError,
                    $"Erreur lors de la création de l’acte dentaire : {ex.Message}");
            }
        }

        public async Task<GeneralPatientDentaire?> GetByIdAsync(int id)
        {
            var acte = await _context.GeneralPatientDentaires.FindAsync(id);
            if (acte == null)
                throw new PatientDentaireException(PatientDentaireErrorCode.NotFound,
                    $"Acte dentaire {id} introuvable.");
            return acte;
        }

        public async Task<IEnumerable<GeneralPatientDentaire>> GetByPatientAsync(int idPatient) =>
            await _context.GeneralPatientDentaires.Where(a => a.IdPatient == idPatient).ToListAsync();

        public async Task<IEnumerable<GeneralPatientDentaire>> GetByConsultationAsync(int idConsultation) =>
            await _context.GeneralPatientDentaires.Where(a => a.IdConsultation == idConsultation).ToListAsync();

        public async Task<IEnumerable<GeneralPatientDentaire>> GetByMedecinAsync(int idMedecin) =>
            await _context.GeneralPatientDentaires.Where(a => a.IdMedecin == idMedecin).ToListAsync();

        public async Task UpdateAsync(GeneralPatientDentaire acte)
        {
            try
            {
                _context.Update(acte);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new PatientDentaireException(PatientDentaireErrorCode.DatabaseError,
                    $"Erreur lors de la mise à jour de l’acte dentaire : {ex.Message}");
            }
        }

        public async Task DeleteAsync(GeneralPatientDentaire acte)
        {
            try
            {
                _context.Remove(acte);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new PatientDentaireException(PatientDentaireErrorCode.DatabaseError,
                    $"Erreur lors de la suppression de l’acte dentaire : {ex.Message}");
            }
        }
    }
}
