using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.LettreMedecin.DTOs;
using SmartMed.Application.Metier.LettreMedecin.Exceptions;
using SmartMed.Application.Metier.LettreMedecin.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class LettreMedecinService : ILettreMedecinService
    {
        private readonly SmartMedDbContext _context;

        public LettreMedecinService(SmartMedDbContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------------
        // CREATE
        // ---------------------------------------------------------
        public async Task<int> CreateLettreAsync(LettreMedecinDto dto)
        {
            if (!_context.GeneralPatients.Any(p => p.Id == dto.IdPatient))
                throw new LettreMedecinException(LettreMedecinErrorCode.PatientNotFound);

            if (dto.IdMedecinSource == dto.IdMedecinDestinataire)
                throw new LettreMedecinException(LettreMedecinErrorCode.MedecinIdentique);

            var entity = new GeneralPatientLettreMedecin
            {
                IdPatient = dto.IdPatient,
                IdMedecinSource = dto.IdMedecinSource,
                IdMedecinDestinataire = dto.IdMedecinDestinataire,
                NomPatient = dto.NomPatient,
                NomMedecinSource = dto.NomMedecinSource,
                NomMedecinDestinataire = dto.NomMedecinDestinataire,
                DateLettre = dto.DateLettre,
                Objet = dto.Objet,
                Contenu = dto.Contenu,
                DocumentPath = dto.DocumentPath,
                IsPortable = dto.IsPortable
            };

            _context.GeneralPatientLettreMedecins.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        // ---------------------------------------------------------
        // GET BY ID (DTO)
        // ---------------------------------------------------------
        public async Task<LettreMedecinDto?> GetLettreByIdAsync(int id)
        {
            var l = await _context.GeneralPatientLettreMedecins
                .FirstOrDefaultAsync(x => x.Id == id);

            if (l == null)
                throw new LettreMedecinException(LettreMedecinErrorCode.LettreNotFound);

            return new LettreMedecinDto
            {
                IdPatient = l.IdPatient,
                NomPatient = l.NomPatient,
                IdMedecinSource = l.IdMedecinSource,
                NomMedecinSource = l.NomMedecinSource,
                IdMedecinDestinataire = l.IdMedecinDestinataire,
                NomMedecinDestinataire = l.NomMedecinDestinataire,
                DateLettre = l.DateLettre,
                Objet = l.Objet,
                Contenu = l.Contenu,
                DocumentPath = l.DocumentPath,
                IsPortable = l.IsPortable
            };
        }

        // ---------------------------------------------------------
        // GET BY PATIENT (DTO)
        // ---------------------------------------------------------
        public async Task<IEnumerable<LettreMedecinDto>> GetLettresByPatientAsync(int idPatient)
        {
            return await _context.GeneralPatientLettreMedecins
                .Where(l => l.IdPatient == idPatient)
                .OrderByDescending(l => l.DateLettre)
                .Select(l => new LettreMedecinDto
                {
                    IdPatient = l.IdPatient,
                    NomPatient = l.NomPatient,
                    IdMedecinSource = l.IdMedecinSource,
                    NomMedecinSource = l.NomMedecinSource,
                    IdMedecinDestinataire = l.IdMedecinDestinataire,
                    NomMedecinDestinataire = l.NomMedecinDestinataire,
                    DateLettre = l.DateLettre,
                    Objet = l.Objet,
                    Contenu = l.Contenu,
                    DocumentPath = l.DocumentPath,
                    IsPortable = l.IsPortable
                })
                .ToListAsync();
        }

        // ---------------------------------------------------------
        // GET BY SOURCE (DTO)
        // ---------------------------------------------------------
        public async Task<IEnumerable<LettreMedecinDto>> GetLettresBySourceAsync(int idMedecinSource)
        {
            return await _context.GeneralPatientLettreMedecins
                .Where(l => l.IdMedecinSource == idMedecinSource)
                .OrderByDescending(l => l.DateLettre)
                .Select(l => new LettreMedecinDto
                {
                    IdPatient = l.IdPatient,
                    NomPatient = l.NomPatient,
                    IdMedecinSource = l.IdMedecinSource,
                    NomMedecinSource = l.NomMedecinSource,
                    IdMedecinDestinataire = l.IdMedecinDestinataire,
                    NomMedecinDestinataire = l.NomMedecinDestinataire,
                    DateLettre = l.DateLettre,
                    Objet = l.Objet,
                    Contenu = l.Contenu,
                    DocumentPath = l.DocumentPath,
                    IsPortable = l.IsPortable
                })
                .ToListAsync();
        }

        // ---------------------------------------------------------
        // GET BY DESTINATAIRE (DTO)
        // ---------------------------------------------------------
        public async Task<IEnumerable<LettreMedecinDto>> GetLettresByDestinataireAsync(int idMedecinDestinataire)
        {
            return await _context.GeneralPatientLettreMedecins
                .Where(l => l.IdMedecinDestinataire == idMedecinDestinataire)
                .OrderByDescending(l => l.DateLettre)
                .Select(l => new LettreMedecinDto
                {
                    IdPatient = l.IdPatient,
                    NomPatient = l.NomPatient,
                    IdMedecinSource = l.IdMedecinSource,
                    NomMedecinSource = l.NomMedecinSource,
                    IdMedecinDestinataire = l.IdMedecinDestinataire,
                    NomMedecinDestinataire = l.NomMedecinDestinataire,
                    DateLettre = l.DateLettre,
                    Objet = l.Objet,
                    Contenu = l.Contenu,
                    DocumentPath = l.DocumentPath,
                    IsPortable = l.IsPortable
                })
                .ToListAsync();
        }

        // ---------------------------------------------------------
        // UPDATE
        // ---------------------------------------------------------
        public async Task<bool> UpdateLettreAsync(int id, LettreMedecinDto dto)
        {
            var lettre = await _context.GeneralPatientLettreMedecins
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lettre == null)
                throw new LettreMedecinException(LettreMedecinErrorCode.LettreNotFound);

            lettre.Objet = dto.Objet ?? lettre.Objet;
            lettre.Contenu = dto.Contenu ?? lettre.Contenu;
            lettre.DocumentPath = dto.DocumentPath ?? lettre.DocumentPath;
            lettre.IsPortable = dto.IsPortable ?? lettre.IsPortable;

            _context.GeneralPatientLettreMedecins.Update(lettre);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------------------------------------------------------
        // DELETE
        // ---------------------------------------------------------
        public async Task<bool> DeleteLettreAsync(int id)
        {
            var lettre = await _context.GeneralPatientLettreMedecins.FirstOrDefaultAsync(l => l.Id == id);

            if (lettre == null)
                throw new LettreMedecinException(LettreMedecinErrorCode.LettreNotFound);

            _context.GeneralPatientLettreMedecins.Remove(lettre);
            await _context.SaveChangesAsync();
            return true; 
        }
    }
}
