using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Ordonnances.Exceptions;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using SmartMed.Application.Metier.PatientBilan.Exceptions;
using SmartMed.Application.Metier.PatientBilan.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    /// <summary>
    /// Service de gestion des bilans médicaux des patients.
    /// Implémente l'interface IPatientBilanService et fournit
    /// les opérations CRUD (Create, Read, Update, Delete/Archive).
    /// </summary>
    public class PatientBilanService : IPatientBilanService
    {
        private readonly SmartMedDbContext _smartMedContext;
        private readonly IdentityContext _identityContext;
        private readonly IMapper _mapper;

        public PatientBilanService(SmartMedDbContext smartMedContext, IdentityContext identityContext, IMapper mapper)
        {
            _smartMedContext = smartMedContext;
            _identityContext = identityContext;
            _mapper = mapper;
        }

        // ---------------------------------------------------
        // CREATE : Ajouter un nouveau bilan
        // ---------------------------------------------------
        public async Task<int> CreateAsync(CreateUpdateBilanDto dto, string? user, CancellationToken ct)
        {
            await EnsurePatientExists(dto.IdPatient, ct);
            await EnsureMedecinExists(dto.IdMedecin, ct);
            await EnsureConsultationExists(dto.IdConsultation, ct);

            var entity = _mapper.Map<GeneralPatientBilan>(dto);

            _smartMedContext.GeneralPatientBilans.Add(entity);
            await _smartMedContext.SaveChangesAsync(ct);

            return entity.Id;
        }

        // ---------------------------------------------------
        // READ : Récupérer un bilan par Id
        // ---------------------------------------------------
        public async Task<PatientBilanDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            var entity = await _smartMedContext.GeneralPatientBilans.FirstOrDefaultAsync(x => x.Id == id, ct);
            return entity is null ? null : _mapper.Map<PatientBilanDto>(entity);
        }

        // ---------------------------------------------------
        // READ : Lister les bilans d’un patient
        // ---------------------------------------------------
        public Task<IReadOnlyList<PatientBilanDto>> ListByPatientAsync(int idPatient, CancellationToken ct)
            => MapBilansAsync(_smartMedContext.GeneralPatientBilans.Where(x => x.IdPatient == idPatient), ct);

        // ---------------------------------------------------
        // READ : Lister les bilans d’une consultation
        // ---------------------------------------------------
        public Task<IReadOnlyList<PatientBilanDto>> ListByConsultationAsync(int idConsultation, CancellationToken ct)
            => MapBilansAsync(_smartMedContext.GeneralPatientBilans.Where(x => x.IdConsultation == idConsultation), ct);

        // ---------------------------------------------------
        // READ : Lister les bilans d’un médecin
        // ---------------------------------------------------
        public Task<IReadOnlyList<PatientBilanDto>> ListByMedecinAsync(int idMedecin, CancellationToken ct)
            => MapBilansAsync(_smartMedContext.GeneralPatientBilans.Where(x => x.IdMedecin == idMedecin), ct);

        // ---------------------------------------------------
        // UPDATE : Mettre à jour un bilan existant
        // ---------------------------------------------------
        public async Task UpdateAsync(int id, CreateUpdateBilanDto dto, string? user, CancellationToken ct)
        {
            var entity = await _smartMedContext.GeneralPatientBilans.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null)
                throw new PatientBilanException(PatientBilanErrorCode.BilanNotFound, $"Impossible de mettre à jour : bilan {id} introuvable.");

            _mapper.Map(dto, entity);
            await _smartMedContext.SaveChangesAsync(ct);
        }

        // ---------------------------------------------------
        // DELETE/ARCHIVE : Supprimer ou archiver un bilan
        // ---------------------------------------------------
        public async Task DeleteOrArchiveAsync(int id, bool archive, string? user, CancellationToken ct)
        {
            var entity = await _smartMedContext.GeneralPatientBilans.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null)
                throw new PatientBilanException(PatientBilanErrorCode.BilanNotFound, $"Impossible de supprimer : bilan {id} introuvable.");

            if (archive)
            {
                entity.DocumentPath = $"ARCHIVED_{entity.DocumentPath}";
                entity.IsArchived = true;
                entity.ArchivedAtUtc = System.DateTime.UtcNow;
                await _smartMedContext.SaveChangesAsync(ct);
            }
            else
            {
                _smartMedContext.GeneralPatientBilans.Remove(entity);
                await _smartMedContext.SaveChangesAsync(ct);
            }
        }

        // ---------------------------------------------------
        // Méthodes privées utilitaires
        // ---------------------------------------------------
        private async Task EnsurePatientExists(int id, CancellationToken ct)
        {
            if (!await _smartMedContext.GeneralPatients.AnyAsync(p => p.Id == id, ct))
                throw new PatientNotFoundException(id);
        }

        private async Task EnsureMedecinExists(int id, CancellationToken ct)
        {
            if (!await _identityContext.Users.AnyAsync(u => u.Id == id, ct))
                throw new PatientBilanException(PatientBilanErrorCode.MedecinNotFound, $"Médecin {id} introuvable.");
        }

        private async Task EnsureConsultationExists(int id, CancellationToken ct)
        {
            if (!await _smartMedContext.GeneralPatientConsultations.AnyAsync(c => c.Id == id, ct))
                throw new PatientBilanException(PatientBilanErrorCode.ConsultationNotFound, $"Consultation {id} introuvable.");
        }

        private async Task<IReadOnlyList<PatientBilanDto>> MapBilansAsync(IQueryable<GeneralPatientBilan> query, CancellationToken ct)
        {
            var entities = await query.OrderByDescending(x => x.DateBilan).ToListAsync(ct);
            return _mapper.Map<IReadOnlyList<PatientBilanDto>>(entities);
        }
    }
}
