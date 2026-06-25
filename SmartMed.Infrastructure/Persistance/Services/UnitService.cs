using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
using SmartMed.Application.Metier.GeneralUnit.Exceptions;
using SmartMed.Application.Metier.GeneralUnit.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class UnitService : IUnitService
    {
        private readonly SmartMedDbContext _context;

        public UnitService(SmartMedDbContext context)
        {
            _context = context;
        }

        // ----------------------------
        // CREATE
        // ----------------------------
        public async Task<GeneralUnit> CreateAsync(UnitDto dto)
        {
            var entity = new GeneralUnit
            {
                Unit = dto.Unit,
                Description = dto.Description,
                IdCabinet = dto.IdCabinet
            };

            _context.GeneralUnits.Add(entity);
            await _context.SaveChangesAsync();

            return entity; // contient le Id généré automatiquement
        }

        // ----------------------------
        // GET BY ID
        // ----------------------------
        public async Task<UnitDto?> GetByIdAsync(int id)
        {
            var unit = await _context.GeneralUnits
                .FirstOrDefaultAsync(u => u.Id == id);

            if (unit == null)
                throw new UnitException(
                    UnitErrorCode.UnitNotFound,
                    $"L'unité {id} n'existe pas."
                );

            return new UnitDto
            {
                Unit = unit.Unit,
                Description = unit.Description,
                IdCabinet = unit.IdCabinet ?? 0
            };
        }

        // ----------------------------
        // GET BY CABINET
        // ----------------------------
        public async Task<IEnumerable<UnitDto>> GetByCabinetAsync(int idCabinet)
        {
            return await _context.GeneralUnits
                .Where(u => u.IdCabinet == idCabinet)
                .Select(u => new UnitDto
                {
                    Unit = u.Unit,
                    Description = u.Description,
                    IdCabinet = u.IdCabinet ?? 0
                })
                .ToListAsync();
        }

        // ----------------------------
        // GET ALL
        // ----------------------------
        public async Task<IEnumerable<UnitDto>> GetAllAsync()
        {
            return await _context.GeneralUnits
                .Select(u => new UnitDto
                {
                    Unit = u.Unit,
                    Description = u.Description,
                    IdCabinet = u.IdCabinet ?? 0
                })
                .ToListAsync();
        }

        // ----------------------------
        // UPDATE
        // ----------------------------
        public async Task<bool> UpdateAsync(int id, UnitDto dto)
        {
            var unit = await _context.GeneralUnits.FindAsync(id);

            if (unit == null)
                throw new UnitException(
                    UnitErrorCode.UnitNotFound,
                    $"Impossible de modifier : l'unité {id} n'existe pas."
                );

            unit.Unit = dto.Unit;
            unit.Description = dto.Description;
            unit.IdCabinet = dto.IdCabinet;

            await _context.SaveChangesAsync();
            return true;
        }

        // ----------------------------
        // DELETE
        // ----------------------------
        public async Task<bool> DeleteAsync(int id)
        {
            var unit = await _context.GeneralUnits.FindAsync(id);

            if (unit == null)
                throw new UnitException(
                    UnitErrorCode.UnitNotFound,
                    $"Impossible de supprimer : l'unité {id} n'existe pas."
                );

            _context.GeneralUnits.Remove(unit);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
