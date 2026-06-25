using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.Consultations.Exceptions;
using SmartMed.Application.Metier.Consultations.Interfaces;
using SmartMed.Application.Metier.Consultations.Mappers;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using SmartMed.Infrastructure.Identity.Contexts;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class GeneralConsultationService : IConsultationService
    {
        private readonly SmartMedDbContext _db;
        private readonly IdentityContext _dbContext;

        public GeneralConsultationService(SmartMedDbContext db, IdentityContext dbContext)
        {
            _dbContext = dbContext;
            _db = db;
        }

        public async Task<int> CreateAsync(CreateConsultationCommand command)

        {
            //  Vérification que le patient existe
            var patientExists = await _db.GeneralPatients.AnyAsync(p => p.Id == command.IdPatient);
            if (!patientExists)
                throw new ConsultationNotFoundException(command.IdPatient);

            //  Vérification que le médecin (utilisateur) existe
            var doctorExists = await _dbContext.Users.AnyAsync(u => u.Id == command.Doctor);
            if (!doctorExists)
                throw new ConsultationNotFoundException(command.Doctor, "Le médecin spécifié est introuvable.");

            //  Mapping et insertion
            var entity = ConsultationMapper.ToEntity(command);
            _db.GeneralConsultations.Add(entity);
            await _db.SaveChangesAsync();

            return entity.Id;
        }

        public async Task<bool> UpdateAsync(UpdateConsultationCommand command)
        {
            var entity = await _db.GeneralConsultations.FindAsync(command.Id);
            if (entity == null)
                throw new ConsultationNotFoundException(command.Id);
            bool modified = false;
            if (entity.Closed != command.Closed)
            {
                entity.Closed = command.Closed;
                modified = true;
            }
            if (entity.EndDate != command.EndDate)
            {
                entity.EndDate = command.EndDate;
                modified = true;
            }
            if (!string.IsNullOrWhiteSpace(command.Result) && entity.Result != command.Result)
            {
                entity.Result = command.Result;
                modified = true;
            }
            if (entity.RestDays != command.RestDays)
            {
                entity.RestDays = command.RestDays;
                modified = true;
            }
            if (!string.IsNullOrWhiteSpace(command.Description) && entity.Description != command.Description)
            {
                entity.Description = command.Description;
                modified = true;
            }
            if (!modified)
                return false;
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {

            var entity = await _db.GeneralConsultations.FindAsync(id);
            if (entity == null)
                throw new ConsultationNotFoundException(id);

            _db.GeneralConsultations.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<List<GeneralConsultationDto>> GetByPatientIdAsync(int patientId)
        {
            var consultations = await _db.GeneralConsultations
                .Where(c => c.IdPatient == patientId)
                .ToListAsync();

            return consultations.Select(ConsultationMapper.ToDto).ToList();
        }
        public async Task<GeneralConsultationDto?> GetByIdAsync(int id)
        {
            var c = await _db.GeneralConsultations.FindAsync(id);
            return c != null ? ConsultationMapper.ToDto(c) : null;
        }
        public async Task<List<GeneralConsultation>> GetByDoctorAsync(int doctorId)
        {
            return await _db.GeneralConsultations
                .Where(c => c.Doctor == doctorId)
                .ToListAsync();
        }
        public async Task<string?> GetDoctorNameAsync(int doctorId)
        {
            return await _dbContext.Users
                .Where(u => u.Id == doctorId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync();
        }
    }
}
