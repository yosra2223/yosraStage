using SmartMed.Domain.Entities.DataMetier;

namespace SmartMed.Application.Metier.ConsultationPatient.Interfaces
{
    public interface IPatientConsultationService
    {
        //  Créer une consultation
        Task<int> CreateAsync(GeneralPatientConsultation consultation, CancellationToken ct = default);

        //  Lire une consultation par Id
        Task<GeneralPatientConsultation> GetByIdAsync(int id, CancellationToken ct = default);

        //  Lister les consultations d’un patient
        Task<List<GeneralPatientConsultation>> GetByPatientAsync(int idPatient, CancellationToken ct = default);

        //  Lister les consultations d’un médecin
        Task<List<GeneralPatientConsultation>> GetByMedecinAsync(int idMedecin, CancellationToken ct = default);

        //  Modifier une consultation
        Task UpdateAsync(int id, string motif, string conclusion, CancellationToken ct = default);

        //  Supprimer une consultation
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
