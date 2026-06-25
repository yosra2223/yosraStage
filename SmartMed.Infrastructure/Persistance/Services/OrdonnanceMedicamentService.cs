using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.OrdonnanceMedicament.Exceptions;
using SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class OrdonnanceMedicamentService : IOrdonnanceMedicamentService
    {
        private readonly SmartMedDbContext _context;

        public OrdonnanceMedicamentService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<GeneralPatientOrdonnanceMedicament> AddMedicamentAsync(
            int idOrdonnance,
            GeneralPatientOrdonnanceMedicament medicament,
            CancellationToken ct = default)
        {
            if (idOrdonnance <= 0)
                throw new MedicamentException(MedicamentErrorCode.InvalidData, "Identifiant d’ordonnance invalide.");

            var existsOrdonnance = await _context.GeneralPatientOrdonnances.AnyAsync(o => o.Id == idOrdonnance, ct);
             if (!existsOrdonnance)
                 throw new MedicamentException(MedicamentErrorCode.NotFound, "Ordonnance introuvable.");

            medicament.IdOrdonnance = idOrdonnance;

            _context.GeneralPatientOrdonnanceMedicaments.Add(medicament);
            await _context.SaveChangesAsync(ct);

            return medicament;
        }

        public async Task<GeneralPatientOrdonnanceMedicament?> GetMedicamentByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            var entity = await _context.GeneralPatientOrdonnanceMedicaments.FindAsync(new object?[] { id }, ct);
            return entity;
        }

        public async Task<IEnumerable<GeneralPatientOrdonnanceMedicament>> GetMedicamentsByOrdonnanceAsync(
            int idOrdonnance,
            CancellationToken ct = default)
        {
            if (idOrdonnance <= 0)
                throw new MedicamentException(MedicamentErrorCode.InvalidData, "Identifiant d’ordonnance invalide.");

            var list = await _context.GeneralPatientOrdonnanceMedicaments
                .Where(m => m.IdOrdonnance == idOrdonnance)
                .ToListAsync(ct);

            return list;
        }

        public async Task<bool> UpdateMedicamentAsync(
            int id,
            GeneralPatientOrdonnanceMedicament medicament,
            CancellationToken ct = default)
        {
            var existing = await _context.GeneralPatientOrdonnanceMedicaments.FindAsync(new object?[] { id }, ct);
            if (existing == null)
                throw new MedicamentException(MedicamentErrorCode.NotFound, "Médicament introuvable.");

            // Mise à jour des champs éditables
            existing.Dosage = medicament.Dosage;
            existing.Frequence = medicament.Frequence;
            existing.Duree = medicament.Duree;
            existing.Commentaire = medicament.Commentaire;

            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> DeleteMedicamentAsync(
            int id,
            CancellationToken ct = default)
        {
            var existing = await _context.GeneralPatientOrdonnanceMedicaments.FindAsync(new object?[] { id }, ct);
            if (existing == null)
                throw new MedicamentException(MedicamentErrorCode.NotFound, "Médicament introuvable.");

            _context.GeneralPatientOrdonnanceMedicaments.Remove(existing);
            await _context.SaveChangesAsync(ct);
            return true;
        }
    }
}
