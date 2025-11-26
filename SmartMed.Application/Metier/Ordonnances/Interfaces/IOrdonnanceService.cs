using SmartMed.Application.Metier.Ordonnances.DTOs;

namespace SmartMed.Application.Metier.Ordonnances.Interfaces
{
    public interface IOrdonnanceService
    {
        Task<int> CreateOrdonnanceAsync(OrdonnanceDto ordonnance, CancellationToken ct = default);
        Task<OrdonnanceDto> GetOrdonnanceByIdAsync(int id, CancellationToken ct = default);
        Task<List<OrdonnanceDto>> GetOrdonnancesByPatientAsync(int idPatient, CancellationToken ct = default);
        Task<List<OrdonnanceDto>> GetOrdonnancesByMedecinAsync(int idMedecin, CancellationToken ct = default);
        Task UpdateOrdonnanceAsync(int id, OrdonnanceDto ordonnance, CancellationToken ct = default);
        Task DeleteOrdonnanceAsync(int id, CancellationToken ct = default);
    }
}
