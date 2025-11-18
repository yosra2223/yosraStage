using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;

namespace SmartMed.Application.Metier.Patients.Queries
{
    public class SearchPatientsQuery : IRequest<List<GeneralPatientDto>>
    {
        public string Nom { get; set; } = string.Empty;

        public SearchPatientsQuery(string nom)
        {
            Nom = nom;
        }

    }
}
