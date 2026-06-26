using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Common.Exceptions;
using SmartMed.Application.Metier.Ordonnances.Exceptions;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SmartMed.Infrastructure.Persistance.Services
{ /// <summary>
  /// Service de gestion des allergies des patients.
  /// Implémente l'interface IPatientAllergieRepository et fournit
  /// les opérations CRUD (Create, Read, Update, Delete).
  /// </summary>
    public class PatientAllergieService : IPatientAllergieRepository
    {
        private readonly SmartMedDbContext _context;
        private readonly IdentityContext _dbContext;
        /// <summary>
        /// Constructeur : injection du DbContext pour accéder à la base de données.
        /// </summary>
        public PatientAllergieService(SmartMedDbContext context, IdentityContext dbContext)
        {
            _context = context;
            _dbContext = dbContext;
        }
        // ---------------------------------------------------
        // CREATE : Ajouter une nouvelle allergie pour un patient
        // ---------------------------------------------------

        public async Task CreateAsync(GeneralPatientAllergie allergie)
        {
            
            //  Vérification patient
            var patientExists = await _context.GeneralPatients
      .AnyAsync(p => p.Id == allergie.IdPatient);

            if (!patientExists)
                throw new PatientNotFoundException(allergie.IdPatient);

            // Vérifie si une allergie identique existe déjà pour ce patient
            var exists = await _context.GeneralPatientAllergies
                .AnyAsync(x => x.IdPatient == allergie.IdPatient && x.Substance == allergie.Substance);


            // Si oui, on lève une exception personnalisée

            if (exists)
                throw new PatientAllergieException(
                    PatientAllergieErrorCode.AllergieAlreadyExists,
                    $"Une allergie à {allergie.Substance} existe déjà pour ce patient."
                );
            // Ajoute la nouvelle allergie et sauvegarde en base

            _context.GeneralPatientAllergies.Add(allergie);
            await _context.SaveChangesAsync();
        }


        // ---------------------------------------------------
        // READ : Récupérer une allergie par son Id
        // ---------------------------------------------------

        public async Task<GeneralPatientAllergie?> GetByIdAsync(int id)
        {
            // Recherche l’allergie par son identifiant
            var allergie = await _context.GeneralPatientAllergies
                .FirstOrDefaultAsync(x => x.Id == id);

            // Si non trouvée, exception personnalisée

            if (allergie == null)
                throw new PatientAllergieException(
                    PatientAllergieErrorCode.AllergieNotFound,
                    $"Allergie avec Id {id} introuvable."
                );

            return allergie;
        }

        // ---------------------------------------------------
        // READ : Récupérer toutes les allergies d’un patient
        // ---------------------------------------------------

        public async Task<IEnumerable<GeneralPatientAllergie>> GetByPatientAsync(int idPatient)
        {
            // Récupère toutes les allergies liées à un patient
            var allergies = await _context.GeneralPatientAllergies
                .Where(x => x.IdPatient == idPatient)
                .ToListAsync();
            // Si aucune allergie trouvée, exception personnalisée

            if (!allergies.Any())
                throw new PatientAllergieException(
                    PatientAllergieErrorCode.PatientHasNoAllergies,
                    $"Le patient {idPatient} n’a aucune allergie enregistrée."
                );

            return allergies;
        }


        // ---------------------------------------------------
        // UPDATE : Mettre à jour une allergie existante
        // ---------------------------------------------------
        public async Task UpdateAsync(GeneralPatientAllergie allergie)
        {
            // Vérifie que l’allergie existe avant mise à jour
            var existing = await GetByIdAsync(allergie.Id);
            if (existing == null)
                throw new PatientAllergieException(
                    PatientAllergieErrorCode.AllergieNotFound,
                    $"Impossible de mettre à jour : allergie {allergie.Id} introuvable."
                );
            // Met à jour l’allergie et sauvegarde en base

            _context.GeneralPatientAllergies.Update(allergie);
            await _context.SaveChangesAsync();
        }


        // ---------------------------------------------------
        // DELETE : Supprimer une allergie existante
        // ---------------------------------------------------

        public async Task DeleteAsync(GeneralPatientAllergie allergie)
        { 
            // Vérifie que l’objet fourni n’est pas nul
            if (allergie == null)
            {
                throw new PatientAllergieException(
                    PatientAllergieErrorCode.ValidationError,
                    "L’objet allergie fourni est nul."
                );
            }
            // Vérifie que l’allergie existe en base
            var existing = await _context.GeneralPatientAllergies
                .FirstOrDefaultAsync(x => x.Id == allergie.Id);

            if (existing == null)
            {
                throw new PatientAllergieException(
                    PatientAllergieErrorCode.AllergieNotFound,
                    $"Impossible de supprimer : allergie avec Id {allergie.Id} introuvable."
                );
            }
            // Supprime l’allergie et sauvegarde en base
            _context.GeneralPatientAllergies.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}
