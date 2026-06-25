using SmartMed.Application.Metier.ExamenPhysique.DTOs;
using SmartMed.Application.Metier.ExamenPhysique.Commands;

namespace SmartMed.Application.Metier.ExamenPhysique.Interfaces
{
    public interface IExamenPhysiqueService
    {
        Task<int> CreateExamenPhysiqueAsync(CreateExamenPhysiqueCommand command);
        Task<ExamenPhysiqueDto> GetByIdAsync(int id);
        Task<IEnumerable<ExamenPhysiqueDto>> GetByPatientAsync(int idPatient);
        Task<IEnumerable<ExamenPhysiqueDto>> GetByConsultationAsync(int idConsultation);
        Task<IEnumerable<ExamenPhysiqueDto>> GetByMedecinAsync(int idMedecin);
        Task UpdateExamenPhysiqueAsync(UpdateExamenPhysiqueCommand command);
        Task DeleteExamenPhysiqueAsync(int id);
    }
}
