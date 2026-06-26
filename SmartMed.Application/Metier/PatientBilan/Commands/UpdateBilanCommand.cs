using MediatR;
using SmartMed.Application.Metier.PatientBilan.DTOs;


namespace SmartMed.Application.Metier.PatientBilan.Commands
{
    /*   // Command : mettre à jour un bilan
       public record UpdateBilanCommand(int Id, CreateUpdateBilanDto Dto, string? User) : IRequest;
   }*/

    public class UpdateBilanCommand : IRequest<bool>
    {
        public int Id { get; set; }                // <- setter ajouté
        public CreateUpdateBilanDto Dto { get; set; }
        public string? User { get; set; }

        public UpdateBilanCommand(int id, CreateUpdateBilanDto dto, string? user = null)
        {
            Id = id;
            Dto = dto;
            User = user;
        }
    }
}
