using SmartMed.Application.Metier.ConfigCabinetTraitmentType.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.Commands;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Interfaces
{
    public interface ITraitmentTypeService
    {
        Task<int> CreateAsync(CreateTraitmentTypeCommand command);
        Task<bool> UpdateAsync(UpdateTraitmentTypeCommand command);
        Task<bool> DeleteAsync(int id);
        Task<TraitmentTypeDto> GetByIdAsync(int id);
        Task<IEnumerable<TraitmentTypeDto>> GetByCabinetAsync(int idCabinet);
        Task<IEnumerable<TraitmentTypeDto>> GetAllAsync();
    }
}
