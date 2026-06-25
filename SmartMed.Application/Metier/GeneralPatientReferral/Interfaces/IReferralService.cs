using SmartMed.Application.Metier.GeneralPatientReferral.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.GeneralPatientReferral.Interfaces
{
    public interface IReferralService
    {
        Task<int> CreateAsync(ReferralDto dto);
        Task UpdateAsync(int id, ReferralDto dto);
        Task DeleteAsync(int id);

        Task<ReferralDto> GetByIdAsync(int id);
        Task<IEnumerable<ReferralDto>> GetByPatientAsync(int idPatient);
        Task<IEnumerable<ReferralDto>> GetBySourceAsync(int idSource);
        Task<IEnumerable<ReferralDto>> GetByCibleAsync(int idCible);
    }
}
