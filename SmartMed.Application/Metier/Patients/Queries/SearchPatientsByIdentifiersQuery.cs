using MediatR;
using SmartMed.Application.Metier.Patients.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Patients.Queries
{
    public class SearchPatientsByIdentifiersQuery : IRequest<List<GeneralPatientDto>>
    {
        public string Value { get; set; }

        public SearchPatientsByIdentifiersQuery(string value)
        {
            Value = value;
        }
    }

}
