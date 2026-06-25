using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using SmartMed.Application.Metier.GeneralPatientReferral.Interfaces;
using SmartMed.Application.Metier.GeneralPatientReferral.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class ReferralService : IReferralService
    {
        private readonly SmartMedDbContext _context;

        public ReferralService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(ReferralDto dto)
        {
            var entity = new GeneralPatientReferral
            {
                IdPatient = dto.IdPatient,
                IdMedecinSource = dto.IdMedecinSource,
                IdMedecinCible = dto.IdMedecinCible,
                IdDocument = dto.IdDocument ?? 0,
                Motif = dto.Motif, 
                DateEnvoi = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            _context.GeneralPatientReferrals.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }
    

        public async Task<ReferralDto> GetByIdAsync(int id)
        {
            var entity = await _context.GeneralPatientReferrals
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null)
                throw new ReferralException(
                    ReferralErrorCode.ReferralNotFound,
                    "Référence médicale introuvable"
                );

            return MapToDto(entity);
        }

        public async Task<IEnumerable<ReferralDto>> GetByPatientAsync(int idPatient)
        {
            var list = await _context.GeneralPatientReferrals
                .AsNoTracking()
                .Where(r => r.IdPatient == idPatient)
                .ToListAsync();

            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<ReferralDto>> GetBySourceAsync(int idSource)
        {
            var list = await _context.GeneralPatientReferrals
                .AsNoTracking()
                .Where(r => r.IdMedecinSource == idSource)
                .ToListAsync();

            return list.Select(MapToDto);
        }

        public async Task<IEnumerable<ReferralDto>> GetByCibleAsync(int idCible)
        {
            var list = await _context.GeneralPatientReferrals
                .AsNoTracking()
                .Where(r => r.IdMedecinCible == idCible)
                .ToListAsync();

            return list.Select(MapToDto);
        }

        public async Task UpdateAsync(int id, ReferralDto dto)
        {
            var entity = await _context.GeneralPatientReferrals.FindAsync(id);

            if (entity == null)
                throw new ReferralException(
                    ReferralErrorCode.ReferralNotFound,
                    "Référence médicale introuvable"
                );

            entity.Motif = dto.Motif;
            entity.IdDocument = (int)dto.IdDocument;


            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.GeneralPatientReferrals.FindAsync(id);

            if (entity == null)
                throw new ReferralException(
                    ReferralErrorCode.ReferralNotFound,
                    "Référence médicale introuvable"
                );

            _context.GeneralPatientReferrals.Remove(entity);
            await _context.SaveChangesAsync();
        }

        private static ReferralDto MapToDto(GeneralPatientReferral r)
        {
            return new ReferralDto
            {
                Id = r.Id,
                IdPatient = r.IdPatient,
                IdMedecinSource = r.IdMedecinSource,
                IdMedecinCible = r.IdMedecinCible,
                IdDocument = r.IdDocument,
                DateEnvoi = r.DateEnvoi,
                Motif = r.Motif
            };
        }
    }
}
