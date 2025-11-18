using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.Patients.Queries
{
    /// <summary>
    /// Requête pour récupérer tous les patients d’un cabinet donné.
    /// </summary>
    public class GetAllPatientsByCabinetIdQuery : IRequest<List<GeneralPatientDto>>
    {
        /// <summary>
        /// Identifiant du cabinet concerné.
        /// </summary>
        public int CabinetId { get; set; }

        public GetAllPatientsByCabinetIdQuery(int cabinetId)
        {
            CabinetId = cabinetId;
        }
    }
}
