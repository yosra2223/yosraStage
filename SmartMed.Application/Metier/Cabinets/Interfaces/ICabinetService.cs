using SmartMed.Application.Metier.Cabinets.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Interfaces
{
    public interface ICabinetService
    {
        Task<int> CreateAsync(CabinetDto dto);
        Task<CabinetDto?> GetByIdAsync(int id);
        Task<List<CabinetDto>> GetAllAsync();
        Task<bool> UpdateAsync(CabinetDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> HasLinkedPatientsAsync(int id);
    }

}
