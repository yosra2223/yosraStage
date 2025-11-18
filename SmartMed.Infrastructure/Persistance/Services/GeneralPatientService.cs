using Azure.Core;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Patients.DTOs;
using SmartMed.Application.Metier.Patients.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class GeneralPatientService : IGeneralPatientService
    {
        private readonly SmartMedDbContext _db;

        public GeneralPatientService(SmartMedDbContext db)
        {
            _db = db;
        }

        public async Task<List<GeneralPatientDto>> SearchByIdentifiersAsync(string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                    return new List<GeneralPatientDto>();

                value = value.Trim().ToLower();

                var patients = await _db.GeneralPatients
                    .AsNoTracking()
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.PhoneNumber) && p.PhoneNumber.ToLower() == value) ||
                        (!string.IsNullOrEmpty(p.Cin) && p.Cin.ToLower() == value) ||
                        (!string.IsNullOrEmpty(p.Cnss) && p.Cnss.ToLower() == value)
                    )
                    .Select(p => MapToDto(p))
                    .ToListAsync();

                return patients;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur recherche patient par identifiants : {ex.Message}");
                return new List<GeneralPatientDto>();
            }
        }

        public async Task<List<GeneralPatientDto>> SearchAsync(string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                    return new List<GeneralPatientDto>();

                value = value.Trim().ToLower();

                var patients = await _db.GeneralPatients
                    .AsNoTracking()
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.FirstName) && p.FirstName.ToLower().Contains(value)) ||
                        (!string.IsNullOrEmpty(p.LastName) && p.LastName.ToLower().Contains(value)) ||
                        (!string.IsNullOrEmpty(p.Email) && p.Email.ToLower().Contains(value))
                    )
                    .Select(p => MapToDto(p))
                    .ToListAsync();

                return patients;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur recherche patient par Nom, Prenom ou Email : {ex.Message}");
                return new List<GeneralPatientDto>();
            }
        }

        public async Task<GeneralPatientDto?> GetByIdAsync(int id)
        {
            try
            {
                var patient = await _db.GeneralPatients
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id);

                return patient == null ? null : MapToDto(patient);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur dans GetByIdAsync : {ex.Message}");
                throw;
            }
        }

        public async Task<int> CreateAsync(GeneralPatientDto dto)
        {
            var patient = MapToEntity(dto);
            patient.CreationDate = DateTime.Now;

            _db.GeneralPatients.Add(patient);
            await _db.SaveChangesAsync();

            return patient.Id;
        }

        public async Task<bool> UpdateAsync(int id, GeneralPatientDto dto)
        {
            var patient = await _db.GeneralPatients.FindAsync(id);
            if (patient == null)
                return false;

            var excluded = new[] { "Id", "CreationDate" };

            foreach (var prop in typeof(GeneralPatientDto).GetProperties())
            {
                if (excluded.Contains(prop.Name)) continue;

                var value = prop.GetValue(dto);
                if (value == null) continue;

                var entityProp = typeof(GeneralPatient).GetProperty(prop.Name);
                if (entityProp == null || !entityProp.CanWrite) continue;

                if (value is string str)
                    entityProp.SetValue(patient, string.IsNullOrWhiteSpace(str) ? null : str.Trim());
                else
                    entityProp.SetValue(patient, value);
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignCabinetAsync(int patientId, int cabinetId)
        {
            var exists = await _db.GeneralPatients
                .AsNoTracking()
                .AnyAsync(p => p.Id == patientId);

            if (!exists)
                return false;

            var patient = new GeneralPatient
            {
                Id = patientId,
                IdCabinet = cabinetId
            };

            _db.Attach(patient);
            _db.Entry(patient).Property(p => p.IdCabinet).IsModified = true;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DisableAsync(int id)
        {
            var patient = await _db.GeneralPatients
                .Where(p => p.Id == id)
                .Select(p => new GeneralPatient { Id = p.Id, Enabled = p.Enabled })
                .FirstOrDefaultAsync();

            if (patient == null)
                return false;

            if (!patient.Enabled)
                return true;

            patient.Enabled = false;
            _db.Entry(patient).Property(p => p.Enabled).IsModified = true;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var exists = await _db.GeneralPatients
                .AsNoTracking()
                .AnyAsync(p => p.Id == id);

            if (!exists)
                return false;

            _db.GeneralPatients.Remove(new GeneralPatient { Id = id });
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<List<GeneralPatientDto>> GetAllByCabinetIdAsync(int cabinetId)
        {
            var patients = await _db.GeneralPatients
                .Where(p => p.IdCabinet == cabinetId)
                .ToListAsync();

            return patients.Select(MapToDto).ToList();
        }

        private static GeneralPatientDto MapToDto(GeneralPatient p)
        {
            return new GeneralPatientDto
            {
                Id = p.Id,
                Prefix = p.Prefix,
                FirstName = p.FirstName,
                LastName = p.LastName,
                BirthDate = p.BirthDate,
                Adresse = p.Adresse,
                PhoneNumber = p.PhoneNumber,
                CIN = p.Cin,
                Email = p.Email,
                Password = p.Password,
                Gender = p.Gender,
                CNSS = p.Cnss,
                HasAssurance = p.HasAssurance,
                Blood = p.Blood,
                StateCivil = p.StateCivil,
                ConjointFirstName = p.ConjointFirstName,
                ConjointLastName = p.ConjointLastName,
                ConjointBirthDate = p.ConjointBirthDate,
                ConjointPhoneNumber = p.ConjointPhoneNumber,
                ConjointCIN = p.ConjointCin,
                ConjointEmail = p.ConjointEmail,
                ConjointBlood = p.ConjointBlood,
                Enabled = p.Enabled,
                Id_Cabinet = p.IdCabinet,
                CreationDate = p.CreationDate
            };
        }

        private static GeneralPatient MapToEntity(GeneralPatientDto dto)
        {
            return new GeneralPatient
            {
                Id = dto.Id,
                Prefix = dto.Prefix.NullIfEmpty(),
                FirstName = dto.FirstName.NullIfEmpty(),
                LastName = dto.LastName.NullIfEmpty(),
                BirthDate = dto.BirthDate ?? default,
                Adresse = dto.Adresse.NullIfEmpty(),
                PhoneNumber = dto.PhoneNumber.NullIfEmpty(),
                Cin = dto.CIN.NullIfEmpty(),
                Email = dto.Email.NullIfEmpty(),
                Password = dto.Password.NullIfEmpty(),
                Gender = dto.Gender,
                Cnss = dto.CNSS.NullIfEmpty(),
                HasAssurance = dto.HasAssurance ?? false,
                Blood = dto.Blood,
                StateCivil = dto.StateCivil ?? 0,
                ConjointFirstName = dto.ConjointFirstName.NullIfEmpty(),
                ConjointLastName = dto.ConjointLastName.NullIfEmpty(),
                ConjointBirthDate = dto.ConjointBirthDate,
                ConjointPhoneNumber = dto.ConjointPhoneNumber.NullIfEmpty(),
                ConjointCin = dto.ConjointCIN.NullIfEmpty(),
                ConjointEmail = dto.ConjointEmail.NullIfEmpty(),
                ConjointBlood = dto.ConjointBlood,
                Enabled = dto.Enabled ?? true,
                IdCabinet = dto.Id_Cabinet,
                CreationDate = dto.CreationDate ?? DateTime.UtcNow
            };
        }
  
    }
    public static class StringExtensions
    {
        public static string? NullIfEmpty(this string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
