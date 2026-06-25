using SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands;
using SmartMed.Application.Metier.PatientHistoriqueMedecin.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Interfaces
{
    public interface IHistoriqueService
    {
        Task<int> CreateHistoriqueAsync(CreateHistoriqueCommand command);

        Task<HistoriqueDto> GetHistoriqueByIdAsync(int id);

        Task<IEnumerable<HistoriqueDto>> GetHistoriquesByPatientAsync(int idPatient);

        Task<IEnumerable<HistoriqueDto>> GetHistoriquesByMedecinAsync(int idMedecin);

        Task UpdateHistoriqueAsync(UpdateHistoriqueCommand command);

        Task DeleteHistoriqueAsync(int id);
    }
}
