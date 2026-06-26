using MediatR;
using SmartMed.Application.Metier.PatientBilan.DTOs;


namespace SmartMed.Application.Metier.PatientBilan.Commands
{
    // Command : créer un bilan
    public record CreateBilanCommand(CreateUpdateBilanDto Dto, string? User) : IRequest<int>;
}
