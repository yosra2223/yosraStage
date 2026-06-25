using MediatR;
using SmartMed.Application.Metier.HistoriqueMedical.DTOs;

namespace SmartMed.Application.Metier.HistoriqueMedical.Commands
{

 public class UpdateHistoriqueCommand : IRequest<int>

    {
        public int Id { get; set; }
    public UpdateHistoriqueMedicalDto Dto { get; set; }
}
}