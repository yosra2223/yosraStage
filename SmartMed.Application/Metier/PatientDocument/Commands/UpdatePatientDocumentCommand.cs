using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;

namespace SmartMed.Application.Metier.PatientDocument.Commands
{
    public class UpdatePatientDocumentCommand : IRequest<Unit>
    {
        public int Id { get; set; }
        public PatientDocumentDto Dto { get; set; }

    public UpdatePatientDocumentCommand(int id, PatientDocumentDto dto)
        {
            Id = id;
            Dto = dto;
        }
    }
}