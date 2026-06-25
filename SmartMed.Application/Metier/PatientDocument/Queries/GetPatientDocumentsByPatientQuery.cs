using MediatR;
using SmartMed.Application.Metier.PatientDocument.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.PatientDocument.Queries
{
    public record GetPatientDocumentsByPatientQuery(
        int IdPatient
    ) : IRequest<List<PatientDocumentDto>>;
}
