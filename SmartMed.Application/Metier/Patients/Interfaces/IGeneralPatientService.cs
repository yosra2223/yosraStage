using SmartMed.Application.Metier.Patients.DTOs;

namespace SmartMed.Application.Metier.Patients.Interfaces
{
    /// <summary>
    /// Interface métier pour la gestion des patients généraux.
    /// </summary>
    public interface IGeneralPatientService
    {
        /// <summary>
        /// Crée un nouveau patient et retourne son identifiant.
        /// </summary>
        /// <param name="dto">Données du patient à créer.</param>
        /// <returns>Identifiant du patient créé.</returns>
        Task<int> CreateAsync(GeneralPatientDto dto);

        /// <summary>
        /// Récupère un patient par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du patient.</param>
        /// <returns>Données du patient ou null si introuvable.</returns>
        Task<GeneralPatientDto?> GetByIdAsync(int id);

        /// <summary>
        /// Recherche les patients par nom ou prénom.
        /// </summary>
        /// <param name="nom">Nom ou prénom à rechercher.</param>
        /// <returns>Liste des patients correspondants.</returns>
        Task<List<GeneralPatientDto>> SearchAsync(string nom);

        /// <summary>
        /// Met à jour les données d’un patient existant.
        /// </summary>
        /// <param name="id">Identifiant du patient.</param>
        /// <param name="dto">Nouvelles données du patient.</param>
        /// <returns>True si la mise à jour a réussi, false sinon.</returns>
        Task<bool> UpdateAsync(int id, GeneralPatientDto dto);

        /// <summary>
        /// Supprime un patient par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du patient.</param>
        /// <returns>True si la suppression a réussi, false sinon.</returns>
        Task<bool> DeleteAsync(int id);


        Task<bool> DisableAsync(int id);


        Task<List<GeneralPatientDto>> SearchByIdentifiersAsync(string value);


        Task<bool> AssignCabinetAsync(int patientId, int cabinetId);
        Task<List<GeneralPatientDto>> GetAllByCabinetIdAsync(int cabinetId);
    }
}
