using SmartMed.Application.Metier.MedicalInformation.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.MedicalInformation.Interfaces
{

        /// <summary>
        /// Interface de gestion des informations médicales d’un cabinet.
        /// Définit les opérations CRUD et d’archivage.
        /// </summary>
        public interface IMedicalInformationService
        {
            // CREATE : Ajouter une nouvelle information médicale
            Task<int> CreateAsync(CreateUpdateMedicalInformationDto dto, string? user, CancellationToken ct);

            // READ : Récupérer une information médicale par Id
            Task<MedicalInformationDto?> GetByIdAsync(int id, CancellationToken ct);

            // READ : Lister les informations médicales d’un cabinet
            Task<IReadOnlyList<MedicalInformationDto>> ListByCabinetAsync(int idCabinet, CancellationToken ct);

            // READ : Lister toutes les informations médicales
            Task<IReadOnlyList<MedicalInformationDto>> ListAllAsync(CancellationToken ct);

            // UPDATE : Mettre à jour une information médicale
            Task UpdateAsync(CreateUpdateMedicalInformationDto dto, int id, string? user, CancellationToken ct);

            // DELETE/ARCHIVE : Supprimer ou archiver une information médicale
            Task DeleteOrArchiveAsync(int id, bool archive, string? user, CancellationToken ct);
        }
    


}
