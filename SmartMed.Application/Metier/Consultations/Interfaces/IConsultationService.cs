using SmartMed.Application.Metier.Consultations.Commands;
using SmartMed.Application.Metier.Consultations.DTOs;
using SmartMed.Application.Metier.HistoriqueMedical.Commands;
using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.Consultations.Interfaces
{
    public interface IConsultationService
    {
        Task<int> CreateAsync(CreateConsultationCommand command);
        Task<bool> UpdateAsync(UpdateConsultationCommand command);
        Task<bool> DeleteAsync(int id);
        Task<List<GeneralConsultationDto>> GetByPatientIdAsync(int patientId);
        Task<GeneralConsultationDto?> GetByIdAsync(int id);
        Task<List<GeneralConsultation>> GetByDoctorAsync(int doctorId);
        Task<string?> GetDoctorNameAsync(int doctorId);
    }
}
