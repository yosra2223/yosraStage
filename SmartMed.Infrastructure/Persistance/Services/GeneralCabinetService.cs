using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Cabinets.DTOs;
using SmartMed.Application.Metier.Cabinets.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;


namespace SmartMed.Infrastructure.Persistance.Services
{
    public class GeneralCabinetService : ICabinetService
    {
        private readonly SmartMedDbContext _db;

        public GeneralCabinetService(SmartMedDbContext db)
        {
            _db = db;
        }
        public async Task<bool> HasLinkedPatientsAsync(int cabinetId)
        {
            return await _db.GeneralPatients.AnyAsync(p => p.IdCabinet == cabinetId);
        }

        public async Task<int> CreateAsync(CabinetDto dto)
        {
            // Vérification de l'existence de la spécialité
            var specialityExists = await _db.GeneralSpecialities.AnyAsync(s => s.Id == dto.Id_Speciality);
            if (!specialityExists)
                throw new ArgumentException($"La spécialité avec l'ID {dto.Id_Speciality} n'existe pas.");

            var entity = new GeneralCabinet
            {
                IdSpeciality = dto.Id_Speciality,
                Name = dto.Name,
                Adresse = dto.Adresse,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                TvaNumber = dto.TvaNumber,
                DefaultConsultationPrice = dto.DefaultConsultationPrice,
                DefaultCurrency = dto.DefaultCurrency,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Description = dto.Description,
                Enabled = dto.Enabled
            };

            _db.GeneralCabinets.Add(entity);
            await _db.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<CabinetDto?> GetByIdAsync(int id)
        {
            var entity = await _db.GeneralCabinets.FindAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<List<CabinetDto>> GetAllAsync()
        {
            return await _db.GeneralCabinets
                .Select(c => MapToDto(c))
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(CabinetDto dto)
        {
            var entity = await _db.GeneralCabinets.FindAsync(dto.Id);
            if (entity == null) return false;

            entity.IdSpeciality = dto.Id_Speciality;
            entity.Name = dto.Name;
            entity.Adresse = dto.Adresse;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.Email = dto.Email;
            entity.TvaNumber = dto.TvaNumber;
            entity.DefaultConsultationPrice = dto.DefaultConsultationPrice;
            entity.DefaultCurrency = dto.DefaultCurrency;
            entity.Latitude = dto.Latitude;
            entity.Longitude = dto.Longitude;
            entity.Description = dto.Description;
            entity.Enabled = dto.Enabled;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.GeneralCabinets.FindAsync(id);
            if (entity == null) return false;

            _db.GeneralCabinets.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
        private static CabinetDto MapToDto(GeneralCabinet c) => new CabinetDto
        {
            Id = c.Id,
            Id_Speciality = c.IdSpeciality,
            Name = c.Name,
            Adresse = c.Adresse,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email,
            TvaNumber = c.TvaNumber,
            DefaultConsultationPrice = c.DefaultConsultationPrice,
            DefaultCurrency = c.DefaultCurrency,
            Latitude = c.Latitude,
            Longitude = c.Longitude,
            Description = c.Description,
            Enabled = c.Enabled
        };
    }

}
