using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Application.Metier.HistoriqueMedical.DTOs;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.HistoriqueMedical.Interface
{
    public interface IHistoriqueMedicalService
    {

        Task<int> CreateAsync(CreateHistoriqueCommand command); // <-- nécessaire
        Task<int> UpdateAsync(UpdateHistoriqueCommand command);

        Task DeleteAsync(int id);

        Task<GeneralPatientHistoriqueMedical?> GetByIdAsync(int id);

        Task<List<GeneralPatientHistoriqueMedical>> GetByPatientAsync(int patientId);

        Task<List<GeneralPatientHistoriqueMedical>> GetByConsultationAsync(int consultationId);
     

        // 🔒 VALIDATIONS FK (OBLIGATOIRES)
        Task<bool> PatientExistsAsync(int patientId);
        Task<bool> ConsultationExistsAsync(int consultationId);
        Task<bool> MedecinExistsAsync(int medecinId);

       
 
    }
}
