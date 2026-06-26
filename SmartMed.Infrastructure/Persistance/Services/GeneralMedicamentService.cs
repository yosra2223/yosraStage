using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Medicaments.DTOs;
using SmartMed.Application.Metier.Medicaments.Exceptions;
using SmartMed.Application.Metier.Medicaments.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
 
        public class GeneralMedicamentService : IGeneralMedicamentService
        {
            private readonly SmartMedDbContext _context;
            private readonly IMapper _mapper;

            public GeneralMedicamentService(SmartMedDbContext context, IMapper mapper)
            {
                _context = context;
                _mapper = mapper;
            }

            public async Task<int> CreateAsync(CreateUpdateGeneralMedicamentDto dto, string? user, CancellationToken ct)
            {
                if (dto.Qte < 0)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.InvalidQuantity,
                        "La quantité ne peut pas être négative."
                    );

                if (dto.IdCabinet is null)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.CabinetNotLinked,
                        "Un médicament doit être rattaché à un cabinet."
                    );

                var entity = _mapper.Map<GeneralMedicament>(dto);
                entity.Id_User_Created = user ?? "system";
                entity.CreatedAt = DateTime.UtcNow;

                _context.GeneralMedicaments.Add(entity);
                await _context.SaveChangesAsync(ct);
                return entity.Id;
            }

            public async Task<GeneralMedicamentDto?> GetByIdAsync(int id, CancellationToken ct)
            {
                var entity = await _context.GeneralMedicaments.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id, ct);

                if (entity is null)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.MedicamentNotFound,
                        $"Médicament {id} introuvable."
                    );

                return _mapper.Map<GeneralMedicamentDto>(entity);
            }

            public async Task<IReadOnlyList<GeneralMedicamentDto>> GetByCabinetAsync(int idCabinet, CancellationToken ct)
            {
                var entities = await _context.GeneralMedicaments
                    .Where(x => x.IdCabinet == idCabinet && !x.IsArchived)
                    .OrderBy(x => x.Name)
                    .ToListAsync(ct);

                if (!entities.Any())
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.MedicamentNotFound,
                        $"Aucun médicament trouvé pour le cabinet {idCabinet}."
                    );

                return _mapper.Map<IReadOnlyList<GeneralMedicamentDto>>(entities);
            }

            public async Task<IReadOnlyList<GeneralMedicamentDto>> ListAllAsync(bool includeArchived, CancellationToken ct)
            {
                var query = _context.GeneralMedicaments.AsNoTracking();
                if (!includeArchived)
                    query = query.Where(x => !x.IsArchived);

                var entities = await query.OrderBy(x => x.Name).ToListAsync(ct);
                return _mapper.Map<IReadOnlyList<GeneralMedicamentDto>>(entities);
            }

            public async Task<bool> UpdateAsync(int id, CreateUpdateGeneralMedicamentDto dto, string? user, CancellationToken ct)
            {
                var entity = await _context.GeneralMedicaments.FirstOrDefaultAsync(x => x.Id == id && !x.IsArchived, ct);
                if (entity is null)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.MedicamentNotFound,
                        $"Médicament {id} introuvable ou archivé."
                    );

                _mapper.Map(dto, entity);
                await _context.SaveChangesAsync(ct);
                return true;
            }

            public async Task<bool> ArchiveAsync(int id, string? user, CancellationToken ct)
            {
                var entity = await _context.GeneralMedicaments.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (entity is null)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.MedicamentNotFound,
                        $"Médicament {id} introuvable."
                    );

                if (entity.IsArchived)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.MedicamentArchived,
                        $"Médicament {id} déjà archivé."
                    );

                entity.IsArchived = true;
                entity.ArchivedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync(ct);
                return true;
            }

            public async Task<bool> DeleteAsync(int id, string? user, CancellationToken ct)
            {
                var entity = await _context.GeneralMedicaments.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (entity is null)
                    throw new GeneralMedicamentException(
                        GeneralMedicamentErrorCode.MedicamentNotFound,
                        $"Médicament {id} introuvable."
                    );

                _context.GeneralMedicaments.Remove(entity);
                await _context.SaveChangesAsync(ct);
                return true;
            }
        }
    


}
