using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;

public class TypeMedicamentService : ITypeMedicamentService
{
    private readonly SmartMedDbContext _context;

    public TypeMedicamentService(SmartMedDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAsync(CreateTypeMedicamentCommand cmd)
    {
        var entity = new GeneralTypeMedicament
        {
            Type = cmd.Type,
            Description = cmd.Description,
            IdCabinet = cmd.IdCabinet
        };

        _context.GeneralTypeMedicaments.Add(entity);
        await _context.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(UpdateTypeMedicamentCommand cmd)
    {
        var entity = await _context.GeneralTypeMedicaments.FindAsync(cmd.Id);

        if (entity == null)
            return false;

        entity.Type = cmd.Type;
        entity.Description = cmd.Description;
        entity.IdCabinet = cmd.IdCabinet;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.GeneralTypeMedicaments.FindAsync(id);

        if (entity == null)
            return false;

        _context.GeneralTypeMedicaments.Remove(entity);
        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<TypeMedicamentDto> GetByIdAsync(int id)
    {
        return await _context.GeneralTypeMedicaments
            .Where(x => x.Id == id)
            .Select(x => new TypeMedicamentDto
            {
                Id = x.Id,
                Type = x.Type,
                Description = x.Description,
                IdCabinet = x.IdCabinet
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<TypeMedicamentDto>> GetByCabinetAsync(int idCabinet)
    {
        return await _context.GeneralTypeMedicaments
            .Where(x => x.IdCabinet == idCabinet)
            .Select(x => new TypeMedicamentDto
            {
                Id = x.Id,
                Type = x.Type,
                Description = x.Description,
                IdCabinet = x.IdCabinet
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<TypeMedicamentDto>> GetAllAsync()
    {
        return await _context.GeneralTypeMedicaments
            .Select(x => new TypeMedicamentDto
            {
                Id = x.Id,
                Type = x.Type,
                Description = x.Description,
                IdCabinet = x.IdCabinet
            })
            .ToListAsync();
    }
}
