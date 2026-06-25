using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class TraitmentTypeService : ITraitmentTypeService
    {
        private readonly SmartMedDbContext _context;

        public TraitmentTypeService(SmartMedDbContext context)
        {
            _context = context;
        }

        // ===================== CREATE =====================
        public async Task<int> CreateAsync(CreateTraitmentTypeCommand cmd)
        {
            var entity = new GeneralTraitmentType
            {
                Label = cmd.Label,
                DeafultPrice = cmd.DefaultPrice,
                Description = cmd.Description,
                IdCabinet = cmd.IdCabinet
            };

            _context.GeneralTraitmentTypes.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        // ===================== UPDATE =====================
        public async Task<bool> UpdateAsync(UpdateTraitmentTypeCommand cmd)
        {
            var entity = await _context.GeneralTraitmentTypes
                .FindAsync(cmd.Id);

            if (entity == null)
                return false;

            entity.Label = cmd.Label;
            entity.DeafultPrice = cmd.DefaultPrice;
            entity.Description = cmd.Description;
            entity.IdCabinet = cmd.IdCabinet;

            await _context.SaveChangesAsync();
            return true;
        }

        // ===================== DELETE =====================
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.GeneralTraitmentTypes
                .FindAsync(id);

            if (entity == null)
                return false;

            _context.GeneralTraitmentTypes.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        // ===================== GET BY ID =====================
        public async Task<TraitmentTypeDto> GetByIdAsync(int id)
        {
            return await _context.GeneralTraitmentTypes
                .Where(x => x.Id == id)
                .Select(x => new TraitmentTypeDto
                {
                    Id = x.Id,
                    Label = x.Label,
                    DefaultPrice = x.DeafultPrice,
                    Description = x.Description,
                    IdCabinet = x.IdCabinet
                })
                .FirstOrDefaultAsync();
        }

        // ===================== GET BY CABINET =====================
        public async Task<IEnumerable<TraitmentTypeDto>> GetByCabinetAsync(int idCabinet)
        {
            return await _context.GeneralTraitmentTypes
                .Where(x => x.IdCabinet == idCabinet)
                .Select(x => new TraitmentTypeDto
                {
                    Id = x.Id,
                    Label = x.Label,
                    DefaultPrice = x.DeafultPrice,
                    Description = x.Description,
                    IdCabinet = x.IdCabinet
                })
                .ToListAsync();
        }

        // ===================== GET ALL =====================
        public async Task<IEnumerable<TraitmentTypeDto>> GetAllAsync()
        {
            return await _context.GeneralTraitmentTypes
                .Select(x => new TraitmentTypeDto
                {
                    Id = x.Id,
                    Label = x.Label,
                    DefaultPrice = x.DeafultPrice,
                    Description = x.Description,
                    IdCabinet = x.IdCabinet
                })
                .ToListAsync();
        }
    }
}
