using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.PatientAllergie.Interfaces;
using SmartMed.Application.Metier.PatientAllergie.Exceptions;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class PatientAllergieService : IPatientAllergieService
    {
        private readonly SmartMedDbContext _context;

        public PatientAllergieService(SmartMedDbContext context)
        {
            _context = context;
        }

        public async Task<long> CreateAsync(GeneralPatientAllergie allergie)
        {
            _context.GeneralPatientAllergies.Add(allergie);
            await _context.SaveChangesAsync();
            return allergie.Id;
        }

        public async Task<GeneralPatientAllergie> GetByIdAsync(int id)
        {
            return await _context.GeneralPatientAllergies.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<GeneralPatientAllergie>> GetByPatientAsync(int idPatient)
        {
            return await _context.GeneralPatientAllergies.Where(x => x.IdPatient == idPatient).ToListAsync();
        }

        public async Task UpdateAsync(GeneralPatientAllergie allergie)
        {
            _context.GeneralPatientAllergies.Update(allergie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.GeneralPatientAllergies.FindAsync(id);
            if (entity != null)
            {
                _context.GeneralPatientAllergies.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
