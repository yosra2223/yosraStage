using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.PatientCertificat.Interfaces
{
    public interface IPatientCertificatService
    {
        Task<int> CreateAsync(GeneralPatientCertificat certificat);
        Task<GeneralPatientCertificat?> GetByIdAsync(int id);
        Task<IEnumerable<GeneralPatientCertificat>> GetByPatientAsync(int idPatient);
        Task<IEnumerable<GeneralPatientCertificat>> GetByMedecinAsync(int idMedecin);
        Task UpdateAsync(GeneralPatientCertificat certificat);
        Task DeleteAsync(GeneralPatientCertificat certificat);
    }
}
