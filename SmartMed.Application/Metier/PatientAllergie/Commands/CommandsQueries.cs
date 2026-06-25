using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System.Collections.Generic;

namespace SmartMed.Application.Metier.PatientAllergie.Commands
{
    public record CreatePatientAllergieCommand(CreatePatientAllergieDto Dto) : IRequest<long>;
    public record UpdatePatientAllergieCommand(int Id, UpdatePatientAllergieDto Dto) : IRequest;
    public record DeletePatientAllergieCommand(int Id) : IRequest;
}

namespace SmartMed.Application.Metier.PatientAllergie.Queries
{
    public record GetPatientAllergieByIdQuery(int Id) : IRequest<PatientAllergieDto>;
    public record GetPatientAllergiesByPatientQuery(int IdPatient) : IRequest<IEnumerable<PatientAllergieDto>>;
}
