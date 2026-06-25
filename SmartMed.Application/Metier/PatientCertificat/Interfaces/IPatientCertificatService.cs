using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.PatientCertificat.Interfaces
{
    public interface IPatientCertificatService
    {
        Task<long> CreateAsync(GeneralPatientCertificat certificat);
        Task<GeneralPatientCertificat?> GetByIdAsync(long id);
        Task<IEnumerable<GeneralPatientCertificat>> GetByPatientAsync(int idPatient);
        Task<IEnumerable<GeneralPatientCertificat>> GetByMedecinAsync(int idMedecin);
        Task UpdateAsync(GeneralPatientCertificat certificat);
        Task DeleteAsync(GeneralPatientCertificat certificat);
    }
}
