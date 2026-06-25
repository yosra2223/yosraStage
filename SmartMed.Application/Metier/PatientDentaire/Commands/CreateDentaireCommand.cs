using MediatR;
using SmartMed.Application.Metier.PatientDentaire.DTOs;

namespace SmartMed.Application.Metier.PatientDentaire.Commands
{
    /// <summary>
    /// Commande pour créer un acte dentaire.
    /// </summary>
    public class CreateDentaireCommand : IRequest<long>
    {
        public CreateDentaireDto Dto { get; }

        public CreateDentaireCommand(CreateDentaireDto dto)
        {
            Dto = dto;
        }
    }
}
