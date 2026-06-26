using SmartMed.Application.Metier.Medicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Medicaments.Interfaces
{

        public interface IGeneralMedicamentService
        {
            /// <summary>
            /// Crée un nouveau médicament.
            /// </summary>
            Task<int> CreateAsync(CreateUpdateGeneralMedicamentDto dto, string? user, CancellationToken ct);

            /// <summary>
            /// Récupère un médicament par son identifiant.
            /// </summary>
            Task<GeneralMedicamentDto?> GetByIdAsync(int id, CancellationToken ct);

            /// <summary>
            /// Liste tous les médicaments d’un cabinet donné.
            /// </summary>
            Task<IReadOnlyList<GeneralMedicamentDto>> GetByCabinetAsync(int idCabinet, CancellationToken ct);

            /// <summary>
            /// Liste tous les médicaments disponibles (optionnellement inclure les archivés).
            /// </summary>
            Task<IReadOnlyList<GeneralMedicamentDto>> ListAllAsync(bool includeArchived, CancellationToken ct);

            /// <summary>
            /// Met à jour un médicament existant.
            /// </summary>
            Task<bool> UpdateAsync(int id, CreateUpdateGeneralMedicamentDto dto, string? user, CancellationToken ct);

            /// <summary>
            /// Archive un médicament (au lieu de suppression définitive).
            /// </summary>
            Task<bool> ArchiveAsync(int id, string? user, CancellationToken ct);

            /// <summary>
            /// Supprime définitivement un médicament.
            /// </summary>
            Task<bool> DeleteAsync(int id, string? user, CancellationToken ct);
        }
    

}
