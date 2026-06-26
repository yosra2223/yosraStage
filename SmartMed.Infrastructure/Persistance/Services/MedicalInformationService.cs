using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.MedicalInformation.DTOs;
using SmartMed.Application.Metier.MedicalInformation.Exceptions;
using SmartMed.Application.Metier.MedicalInformation.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    
        /// <summary>
        /// Service de gestion des informations médicales d’un cabinet.
        /// Implémente l’interface IMedicalInformationService et fournit
        /// les opérations CRUD (Create, Read, Update, Delete/Archive).
        /// </summary>
        public class MedicalInformationService : IMedicalInformationService
    {
            private readonly SmartMedDbContext _smartMedContext;
            private readonly IMapper _mapper;

            public MedicalInformationService(SmartMedDbContext smartMedContext, IMapper mapper)
            {
                _smartMedContext = smartMedContext;
                _mapper = mapper;
            }

            // ---------------------------------------------------
            // CREATE : Ajouter une nouvelle information médicale
            // ---------------------------------------------------
            public async Task<int> CreateAsync(CreateUpdateMedicalInformationDto dto, string? user, CancellationToken ct)
            {
                await EnsureCabinetExists(dto.IdCabinet, ct);

                var entity = _mapper.Map<GeneralMedicalInformation>(dto);

                _smartMedContext.GeneralMedicalInformations.Add(entity);
                await _smartMedContext.SaveChangesAsync(ct);

                return entity.Id;
            }

            // ---------------------------------------------------
            // READ : Récupérer une information médicale par Id
            // ---------------------------------------------------
            public async Task<MedicalInformationDto?> GetByIdAsync(int id, CancellationToken ct)
            {
                var entity = await _smartMedContext.GeneralMedicalInformations
                    .FirstOrDefaultAsync(x => x.Id == id, ct);

                return entity is null ? null : _mapper.Map<MedicalInformationDto>(entity);
            }

            // ---------------------------------------------------
            // READ : Lister les informations médicales d’un cabinet
            // ---------------------------------------------------
            public Task<IReadOnlyList<MedicalInformationDto>> ListByCabinetAsync(int idCabinet, CancellationToken ct)
                => MapInformationsAsync(_smartMedContext.GeneralMedicalInformations.Where(x => x.IdCabinet == idCabinet), ct);

            // ---------------------------------------------------
            // READ : Lister toutes les informations médicales
            // ---------------------------------------------------
            public Task<IReadOnlyList<MedicalInformationDto>> ListAllAsync(CancellationToken ct)
                => MapInformationsAsync(_smartMedContext.GeneralMedicalInformations.AsQueryable(), ct);

        // ---------------------------------------------------
        // UPDATE : Mettre à jour une information médicale
        // ---------------------------------------------------
        // Service
        public async Task UpdateAsync(CreateUpdateMedicalInformationDto dto, int id, string? user, CancellationToken ct)
        {
            var entity = await _smartMedContext.GeneralMedicalInformations.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is null)
                throw new MedicalInformationException(MedicalInformationErrorCode.InformationNotFound, $"Impossible de mettre à jour : information {id} introuvable.");

            _mapper.Map(dto, entity);
            await _smartMedContext.SaveChangesAsync(ct);
        }


        // ---------------------------------------------------
        // DELETE/ARCHIVE : Supprimer ou archiver une information médicale
        // ---------------------------------------------------
        public async Task DeleteOrArchiveAsync(int id, bool archive, string? user, CancellationToken ct)
            {
                var entity = await _smartMedContext.GeneralMedicalInformations.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (entity is null)
                    throw new MedicalInformationException(MedicalInformationErrorCode.InformationNotFound, $"Impossible de supprimer : information {id} introuvable.");

                if (archive)
                {
                    entity.Label = $"ARCHIVED_{entity.Label}";
                    entity.IsArchived = true;
                    entity.ArchivedAtUtc = System.DateTime.UtcNow;
                    await _smartMedContext.SaveChangesAsync(ct);
                }
                else
                {
                    _smartMedContext.GeneralMedicalInformations.Remove(entity);
                    await _smartMedContext.SaveChangesAsync(ct);
                }
            }

            // ---------------------------------------------------
            // Méthodes privées utilitaires
            // ---------------------------------------------------
            private async Task EnsureCabinetExists(int idCabinet, CancellationToken ct)
            {
                if (!await _smartMedContext.GeneralCabinets.AnyAsync(c => c.Id == idCabinet, ct))
                    throw new MedicalInformationException(MedicalInformationErrorCode.CabinetNotFound, $"Cabinet {idCabinet} introuvable.");
            }

            private async Task<IReadOnlyList<MedicalInformationDto>> MapInformationsAsync(IQueryable<GeneralMedicalInformation> query, CancellationToken ct)
            {
                var entities = await query.OrderBy(x => x.Label).ToListAsync(ct);
                return _mapper.Map<IReadOnlyList<MedicalInformationDto>>(entities);
            }
        }
    

}
