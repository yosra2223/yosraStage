using SmartMed.Application.Metier.Allergies.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Interfaces
{
   
        public interface IGeneralAllergyService
        {
            Task<int> CreateAsync(CreateUpdateGeneralAllergyDto dto, string? user, CancellationToken ct);
            Task<GeneralAllergyDto?> GetByIdAsync(int id, CancellationToken ct);
            Task<IReadOnlyList<GeneralAllergyDto>> ListAllAsync(bool includeArchived, CancellationToken ct);
            Task UpdateAsync(int id, CreateUpdateGeneralAllergyDto dto, string? user, CancellationToken ct);
            Task ArchiveAsync(int id, string? user, CancellationToken ct);
            Task DeleteAsync(int id, string? user, CancellationToken ct);
        }
    

}
