using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;

namespace SmartMed.Application.Metier.PatientDocument.Commands
{
    public record CreatePatientDocumentCommand(
        PatientDocumentDto Dto
    ) : IRequest<int>;
}
