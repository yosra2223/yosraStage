using SmartMed.Application.Metier.LettreMedecin.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.LettreMedecin.Interfaces
{
    public interface ILettreMedecinService
    {
        Task<int> CreateLettreAsync(LettreMedecinDto dto);
        Task<LettreMedecinDto?> GetLettreByIdAsync(int id);
        Task<IEnumerable<LettreMedecinDto>> GetLettresByPatientAsync(int idPatient);
        Task<IEnumerable<LettreMedecinDto>> GetLettresBySourceAsync(int idMedecinSource);
        Task<IEnumerable<LettreMedecinDto>> GetLettresByDestinataireAsync(int idMedecinDestinataire);
        Task<bool> UpdateLettreAsync(int id, LettreMedecinDto dto);
        Task<bool> DeleteLettreAsync(int id);
    }
}
