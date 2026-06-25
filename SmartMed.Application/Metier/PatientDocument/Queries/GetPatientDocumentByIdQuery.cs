
using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;

namespace SmartMed.Application.Metier.PatientDocument.Queries
{
    public record GetPatientDocumentByIdQuery(int Id)
        : IRequest<PatientDocumentDto>;
}
