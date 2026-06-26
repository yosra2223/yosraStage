using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Interfaces
{
    public interface IPatientAllergieRepository
    {
        Task<GeneralPatientAllergie?> GetByIdAsync(int id);
        Task<IEnumerable<GeneralPatientAllergie>> GetByPatientAsync(int idPatient);
        Task CreateAsync(GeneralPatientAllergie allergie);
        Task UpdateAsync(GeneralPatientAllergie allergie);
        Task DeleteAsync(GeneralPatientAllergie allergie);
    }
}
