using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.OrdonnanceMedicament.Interfaces
{
    public interface IOrdonnanceMedicamentService
    {
        Task<GeneralPatientOrdonnanceMedicament> AddMedicamentAsync(
            int idOrdonnance,
            GeneralPatientOrdonnanceMedicament medicament,
            CancellationToken ct = default);

        Task<GeneralPatientOrdonnanceMedicament?> GetMedicamentByIdAsync(
            int id,
            CancellationToken ct = default);

        Task<IEnumerable<GeneralPatientOrdonnanceMedicament>> GetMedicamentsByOrdonnanceAsync(
            int idOrdonnance,
            CancellationToken ct = default);

        Task<bool> UpdateMedicamentAsync(
            int id,
            GeneralPatientOrdonnanceMedicament medicament,
            CancellationToken ct = default);

        Task<bool> DeleteMedicamentAsync(
            int id,
            CancellationToken ct = default);
    }
}
