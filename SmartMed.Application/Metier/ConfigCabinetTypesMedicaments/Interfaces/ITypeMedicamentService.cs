using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Commands;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Interfaces
{
    public interface ITypeMedicamentService
    {
        Task<int> CreateAsync(CreateTypeMedicamentCommand command);
        Task<bool> UpdateAsync(UpdateTypeMedicamentCommand command);
        Task<bool> DeleteAsync(int id);
        Task<TypeMedicamentDto> GetByIdAsync(int id);
        Task<IEnumerable<TypeMedicamentDto>> GetByCabinetAsync(int idCabinet);
        Task<IEnumerable<TypeMedicamentDto>> GetAllAsync();
    }

}
