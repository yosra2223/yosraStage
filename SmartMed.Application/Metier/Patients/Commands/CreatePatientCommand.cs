using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;

namespace SmartMed.Application.Metier.Patients.Commands
{
    /// <summary>
    /// Commande pour créer un nouveau patient.
    /// </summary>
    public class CreatePatientCommand : IRequest<int>
    {
        /// <summary>
        /// Données du patient à créer.
        /// </summary>
        public GeneralPatientDto Dto { get; set; }

        public CreatePatientCommand(GeneralPatientDto dto)
        {
            Dto = dto;
        }
    }
}
