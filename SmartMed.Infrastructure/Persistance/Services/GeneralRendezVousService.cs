using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.RendezVous.DTOs;
using SmartMed.Application.Metier.RendezVous.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class GeneralRendezVousService : IRendezVousService
    {
        private readonly SmartMedDbContext _context;

        public GeneralRendezVousService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(RendezVousDto dto)
        {
           
            var entity = new GeneralRendezVou
            {
                IdPatient = dto.IdPatient,
                IdCabinet = dto.IdCabinet,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Note = dto.Note ?? string.Empty,
                Closed = dto.Closed,
                IdConsultation = dto.IdConsultation
            };

            _context.GeneralRendezVous.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(RendezVousDto dto)
        {
            var entity = await _context.GeneralRendezVous.FindAsync(dto.Id);
            if (entity == null) return false;

            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.Note = dto.Note ?? string.Empty;
            entity.Closed = dto.Closed;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelAsync(int id)
        {
            var entity = await _context.GeneralRendezVous.FindAsync(id);
            if (entity == null) return false;

            entity.Closed = true; // annulation logique
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RendezVousDto?> GetByIdAsync(int id)
        {
            var entity = await _context.GeneralRendezVous
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null) return null;

            return new RendezVousDto
            {
                Id = entity.Id,
                IdPatient = entity.IdPatient,
                IdCabinet = entity.IdCabinet,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Note = entity.Note,
                Closed = entity.Closed,
                IdConsultation = entity.IdConsultation
            };
        }

        public async Task<List<RendezVousDto>> GetAllAsync()
        {
            return await _context.GeneralRendezVous
                .AsNoTracking()
                .Select(r => new RendezVousDto
                {
                    Id = r.Id,
                    IdPatient = r.IdPatient,
                    IdCabinet = r.IdCabinet,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Note = r.Note,
                    Closed = r.Closed,
                    IdConsultation = r.IdConsultation
                }).ToListAsync();
        }

        public async Task<List<RendezVousDto>> GetByPatientAsync(int idPatient)
        {
            return await _context.GeneralRendezVous
                .AsNoTracking()
                .Where(r => r.IdPatient == idPatient)
                .Select(r => new RendezVousDto
                {
                    Id = r.Id,
                    IdPatient = r.IdPatient,
                    IdCabinet = r.IdCabinet,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Note = r.Note,
                    Closed = r.Closed,
                    IdConsultation = r.IdConsultation
                }).ToListAsync();
        }

        public async Task<List<RendezVousDto>> GetByCabinetAsync(int idCabinet)
        {
            return await _context.GeneralRendezVous
                .AsNoTracking()
                .Where(r => r.IdCabinet == idCabinet)
                .Select(r => new RendezVousDto
                {
                    Id = r.Id,
                    IdPatient = r.IdPatient,
                    IdCabinet = r.IdCabinet,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Note = r.Note,
                    Closed = r.Closed,
                    IdConsultation = r.IdConsultation
                }).ToListAsync();
        }
    }
}
