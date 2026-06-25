using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;

namespace SmartMed.Application.Metier.Patients.Queries
{
    public class GetPatientByIdQuery : IRequest<GeneralPatientDto>
    {
        public int Id { get; }

        public GetPatientByIdQuery(int id)
        {
            Id = id;
        }
    }
}
