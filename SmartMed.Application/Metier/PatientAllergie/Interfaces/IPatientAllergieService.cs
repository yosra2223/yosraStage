using SmartMed.Domain.Entities.DataMetier;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Interfaces
{
    public interface IPatientAllergieService
    {
        Task<long> CreateAsync(GeneralPatientAllergie allergie);
        Task<GeneralPatientAllergie> GetByIdAsync(int id);
        Task<IEnumerable<GeneralPatientAllergie>> GetByPatientAsync(int idPatient);
        Task UpdateAsync(GeneralPatientAllergie allergie);
        Task DeleteAsync(int id);
    }
}
