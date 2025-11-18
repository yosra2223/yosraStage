using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartMed.Application.Metier.RendezVous.DTOs;

namespace SmartMed.Application.Metier.RendezVous.Interfaces
{
    public interface IRendezVousService
    {
        Task<int> CreateAsync(RendezVousDto dto);
        Task<bool> UpdateAsync(RendezVousDto dto);
        Task<bool> CancelAsync(int id);
        Task<RendezVousDto?> GetByIdAsync(int id);
        Task<List<RendezVousDto>> GetAllAsync();
        Task<List<RendezVousDto>> GetByPatientAsync(int idPatient);
        Task<List<RendezVousDto>> GetByCabinetAsync(int idCabinet);
    }
}
