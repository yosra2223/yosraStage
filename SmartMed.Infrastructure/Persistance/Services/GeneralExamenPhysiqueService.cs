using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.ExamenPhysique.Commands;
using SmartMed.Application.Metier.ExamenPhysique.DTOs;
using SmartMed.Application.Metier.ExamenPhysique.Exceptions;
using SmartMed.Application.Metier.ExamenPhysique.Interfaces;
using SmartMed.Application.Metier.Patients.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class GeneralExamenPhysiqueService : IExamenPhysiqueService
    {
        private readonly SmartMedDbContext _context;
        private readonly IdentityContext _contextIdentity;

        public GeneralExamenPhysiqueService(SmartMedDbContext context , IdentityContext contextIdentity)
        {
            _context = context;
            _contextIdentity = contextIdentity;
        }

        //  Créer un examen physique
        public async Task<int> CreateExamenPhysiqueAsync(CreateExamenPhysiqueCommand command)
        {
            //  Vérification utilisateur (médecin via Identity)
            var userExists = await _contextIdentity.Users
                .AnyAsync(u => u.Id == command.IdMedecin);

            if (!userExists)
                throw new UserNotFoundException(command.IdMedecin, "Le User spécifié est introuvable.");

            //  Vérification patient
            var patientExists = await _context.GeneralPatients
                .AnyAsync(p => p.Id == command.IdPatient);

            if (!patientExists)
                throw new PatientNotFoundException(command.IdPatient);

            //  Vérification consultation
            var consultationExists = await _context.GeneralPatientConsultations
                .AnyAsync(c => c.Id == command.IdConsultation);

            if (!consultationExists)
                throw new ConsultationNotFoundException(command.IdConsultation);

            //  Création de l’examen physique
            var entity = new GeneralPatientExamenPhysique
            {
                IdConsultation = command.IdConsultation,
                IdPatient = command.IdPatient,
                IdMedecin = command.IdMedecin,
                EtatGeneral = command.EtatGeneral,
                Inspection = command.Inspection,
                ExamenCardiaque = command.ExamenCardiaque,
                ExamenPulmonaire = command.ExamenPulmonaire,
                ExamenAbdominal = command.ExamenAbdominal,
                ExamenNeurologique = command.ExamenNeurologique,
                ExamenLocomoteur = command.ExamenLocomoteur,
                ExamenOrl = command.ExamenORL,
                ExamenDermatologique = command.ExamenDermatologique,
                ExamenUroGenital = command.ExamenUroGenital,
                ExamenPsychique = command.ExamenPsychique,
                ExamenGlobal = command.ExamenGlobal,
                Observations = command.Observations,
                ScoreGravite = command.ScoreGravite,
                Commentaire = command.Commentaire,
                DateCreation = DateTime.Now
            };

            _context.GeneralPatientExamenPhysiques.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }


        // Lire par Id
        public async Task<ExamenPhysiqueDto> GetByIdAsync(int id)
        {
            var entity = await _context.GeneralPatientExamenPhysiques
                .FirstOrDefaultAsync(e => e.Id == id);

            if (entity == null)
                throw new ExamenPhysiqueNotFoundException(id);

            return MapToDto(entity);
        }

        // Lire par patient
        public async Task<IEnumerable<ExamenPhysiqueDto>> GetByPatientAsync(int idPatient)
        {
            var entities = await _context.GeneralPatientExamenPhysiques
                .Where(e => e.IdPatient == idPatient)
                .ToListAsync();

            return entities.Select(MapToDto);
        }

        // Lire par consultation
        public async Task<IEnumerable<ExamenPhysiqueDto>> GetByConsultationAsync(int idConsultation)
        {
            var entities = await _context.GeneralPatientExamenPhysiques
                .Where(e => e.IdConsultation == idConsultation)
                .ToListAsync();

            return entities.Select(MapToDto);
        }

        // Lire par médecin
        public async Task<IEnumerable<ExamenPhysiqueDto>> GetByMedecinAsync(int idMedecin)
        {
            var entities = await _context.GeneralPatientExamenPhysiques
                .Where(e => e.IdMedecin == idMedecin)
                .ToListAsync();

            return entities.Select(MapToDto);
        }

        //  Mise à jour
        public async Task UpdateExamenPhysiqueAsync(UpdateExamenPhysiqueCommand command)
        {
            var entity = await _context.GeneralPatientExamenPhysiques.FindAsync(command.Id);
            if (entity == null)
                throw new ExamenPhysiqueNotFoundException(command.Id);

            entity.EtatGeneral = command.EtatGeneral;
            entity.Inspection = command.Inspection;
            entity.ExamenCardiaque = command.ExamenCardiaque;
            entity.ExamenPulmonaire = command.ExamenPulmonaire;
            entity.ExamenAbdominal = command.ExamenAbdominal;
            entity.ExamenNeurologique = command.ExamenNeurologique;
            entity.ExamenLocomoteur = command.ExamenLocomoteur;
            entity.ExamenOrl = command.ExamenORL;
            entity.ExamenDermatologique = command.ExamenDermatologique;
            entity.ExamenUroGenital = command.ExamenUroGenital;
            entity.ExamenPsychique = command.ExamenPsychique;
            entity.ExamenGlobal = command.ExamenGlobal;
            entity.Observations = command.Observations;
            entity.ScoreGravite = command.ScoreGravite;
            entity.Commentaire = command.Commentaire;

            await _context.SaveChangesAsync();
        }

        // 🔹 Suppression
        public async Task DeleteExamenPhysiqueAsync(int id)
        {
            var entity = await _context.GeneralPatientExamenPhysiques.FindAsync(id);
            if (entity == null)
                throw new ExamenPhysiqueNotFoundException(id);

            _context.GeneralPatientExamenPhysiques.Remove(entity);
            await _context.SaveChangesAsync();
        }

        // Helper : mapping vers DTO
        private ExamenPhysiqueDto MapToDto(GeneralPatientExamenPhysique entity) => new ExamenPhysiqueDto
        {
            Id = entity.Id,
            IdConsultation = entity.IdConsultation,
            IdPatient = entity.IdPatient,
            IdMedecin = entity.IdMedecin,
            EtatGeneral = entity.EtatGeneral,
            Inspection = entity.Inspection,
            ExamenCardiaque = entity.ExamenCardiaque,
            ExamenPulmonaire = entity.ExamenPulmonaire,
            ExamenAbdominal = entity.ExamenAbdominal,
            ExamenNeurologique = entity.ExamenNeurologique,
            ExamenLocomoteur = entity.ExamenLocomoteur,
            ExamenORL = entity.ExamenOrl,
            ExamenDermatologique = entity.ExamenDermatologique,
            ExamenUroGenital = entity.ExamenUroGenital,
            ExamenPsychique = entity.ExamenPsychique,
            ExamenGlobal = entity.ExamenGlobal,
            Observations = entity.Observations,
            ScoreGravite = entity.ScoreGravite,
            Commentaire = entity.Commentaire,
            DateCreation = entity.DateCreation
        };
    }
}
