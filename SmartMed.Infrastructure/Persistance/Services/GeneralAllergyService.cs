using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Allergies.DTOs;
using SmartMed.Application.Metier.Allergies.Interfaces;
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
        /// Service de gestion des allergies globales.
        /// Fournit les opérations CRUD (Create, Read, Update, Archive/Delete).
        /// </summary>
        public class GeneralAllergyService : IGeneralAllergyService
        {
            private readonly SmartMedDbContext _smartMedContext;
            private readonly IMapper _mapper;

            public GeneralAllergyService(SmartMedDbContext smartMedContext, IMapper mapper)
            {
                _smartMedContext = smartMedContext;
                _mapper = mapper;
            }

            // ---------------------------------------------------
            // CREATE : Ajouter une nouvelle allergie globale
            // ---------------------------------------------------
            public async Task<int> CreateAsync(CreateUpdateGeneralAllergyDto dto, string? user, CancellationToken ct)
            {
                // Vérifier doublon
                var exists = await _smartMedContext.GeneralAllergies
                    .AnyAsync(a => !a.IsArchived && a.Allergy == dto.Allergy, ct);

                if (exists)
                    throw new InvalidOperationException("Cette allergie existe déjà dans le dictionnaire.");

                var entity = _mapper.Map<GeneralAllergy>(dto);
                entity.Id_User_Created = user ?? "system";
                entity.CreatedAt = DateTime.UtcNow;

                _smartMedContext.GeneralAllergies.Add(entity);
                await _smartMedContext.SaveChangesAsync(ct);

                return entity.Id;
            }

            // ---------------------------------------------------
            // READ : Récupérer une allergie par Id
            // ---------------------------------------------------
            public async Task<GeneralAllergyDto?> GetByIdAsync(int id, CancellationToken ct)
            {
                var entity = await _smartMedContext.GeneralAllergies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id, ct);

                return entity is null ? null : _mapper.Map<GeneralAllergyDto>(entity);
            }

            // ---------------------------------------------------
            // READ : Lister toutes les allergies
            // ---------------------------------------------------
            public async Task<IReadOnlyList<GeneralAllergyDto>> ListAllAsync(bool includeArchived, CancellationToken ct)
            {
                var query = _smartMedContext.GeneralAllergies.AsNoTracking();

                if (!includeArchived)
                    query = query.Where(x => !x.IsArchived);

                var entities = await query.OrderBy(x => x.Allergy).ToListAsync(ct);
                return _mapper.Map<IReadOnlyList<GeneralAllergyDto>>(entities);
            }

            // ---------------------------------------------------
            // UPDATE : Mettre à jour une allergie existante
            // ---------------------------------------------------
            public async Task UpdateAsync(int id, CreateUpdateGeneralAllergyDto dto, string? user, CancellationToken ct)
            {
                var entity = await _smartMedContext.GeneralAllergies
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsArchived, ct);

                if (entity is null)
                    throw new KeyNotFoundException($"Allergie {id} introuvable ou archivée.");

                // Vérifier doublon si le nom change
                var nameChanged = entity.Allergy != dto.Allergy;
                if (nameChanged)
                {
                    var exists = await _smartMedContext.GeneralAllergies
                        .AnyAsync(a => !a.IsArchived && a.Allergy == dto.Allergy && a.Id != id, ct);

                    if (exists)
                        throw new InvalidOperationException("Une allergie avec ce nom existe déjà.");
                }

                _mapper.Map(dto, entity);
                await _smartMedContext.SaveChangesAsync(ct);
            }

            // ---------------------------------------------------
            // ARCHIVE : Archiver une allergie
            // ---------------------------------------------------
            public async Task ArchiveAsync(int id, string? user, CancellationToken ct)
            {
                var entity = await _smartMedContext.GeneralAllergies.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (entity is null)
                    throw new KeyNotFoundException($"Allergie {id} introuvable.");

                if (entity.IsArchived)
                    throw new InvalidOperationException($"Allergie {id} déjà archivée.");

                entity.IsArchived = true;
                entity.ArchivedAt = DateTime.UtcNow;

                await _smartMedContext.SaveChangesAsync(ct);
            }

            // ---------------------------------------------------
            // DELETE : Supprimer définitivement une allergie
            // ---------------------------------------------------
            public async Task DeleteAsync(int id, string? user, CancellationToken ct)
            {
                var entity = await _smartMedContext.GeneralAllergies.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (entity is null)
                    throw new KeyNotFoundException($"Allergie {id} introuvable.");

                _smartMedContext.GeneralAllergies.Remove(entity);
                await _smartMedContext.SaveChangesAsync(ct);
            }
        }
    


}
