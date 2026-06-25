using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.Interfaces
{
    public interface IPatientDentaireService 
    {
        Task<long> CreateAsync(GeneralPatientDentaire acte);
        Task<GeneralPatientDentaire?> GetByIdAsync(int id);
        Task<IEnumerable<GeneralPatientDentaire>> GetByPatientAsync(int idPatient);
        Task<IEnumerable<GeneralPatientDentaire>> GetByConsultationAsync(int idConsultation); 
        Task<IEnumerable<GeneralPatientDentaire>> GetByMedecinAsync(int idMedecin); 
        Task UpdateAsync(GeneralPatientDentaire acte); 
        Task DeleteAsync(GeneralPatientDentaire acte);
    }
}
