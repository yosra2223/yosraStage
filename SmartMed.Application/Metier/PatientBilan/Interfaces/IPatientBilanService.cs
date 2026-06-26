using SmartMed.Application.Metier.PatientBilan.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Interfaces
{
    public interface IPatientBilanService
    {
        Task<int> CreateAsync(CreateUpdateBilanDto dto, string? user, CancellationToken ct);
        Task<PatientBilanDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyList<PatientBilanDto>> ListByPatientAsync(int idPatient, CancellationToken ct);
        Task<IReadOnlyList<PatientBilanDto>> ListByConsultationAsync(int idConsultation, CancellationToken ct);
        Task<IReadOnlyList<PatientBilanDto>> ListByMedecinAsync(int idMedecin, CancellationToken ct);
        Task UpdateAsync(int id, CreateUpdateBilanDto dto, string? user, CancellationToken ct);
        Task DeleteOrArchiveAsync(int id, bool archive, string? user, CancellationToken ct);
    }
}
