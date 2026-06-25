using SmartMed.Application.Metier.PatientDocument.DTOs;
namespace SmartMed.Application.Metier.PatientDocument.Interfaces
{
    public interface IPatientDocument
{
    Task<int> CreateAsync(PatientDocumentDto dto);
    Task UpdateAsync(int id, PatientDocumentDto dto);
    Task DeleteAsync(int id);

    Task<PatientDocumentDto> GetByIdAsync(int id);
    Task<List<PatientDocumentDto>> GetByPatientAsync(int idPatient);
    Task<List<PatientDocumentDto>> GetByConsultationAsync(int idConsultation);
    Task<List<PatientDocumentDto>> GetByMedecinAsync(int idMedecin);
    }
}