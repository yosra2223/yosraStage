using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartMed.Application.Metier.GeneralUnit.DTOs;
namespace SmartMed.Application.Metier.GeneralUnit.Interfaces
{
    public interface IUnitService
    {
        Task<SmartMed.Domain.Entities.DataMetier.GeneralUnit> CreateAsync(UnitDto dto);
        Task<UnitDto?> GetByIdAsync(int id);
        Task<IEnumerable<UnitDto>> GetByCabinetAsync(int idCabinet);
        Task<IEnumerable<UnitDto>> GetAllAsync();
        Task<bool> UpdateAsync(int id, UnitDto dto);
        Task<bool> DeleteAsync(int id);

    }
}
