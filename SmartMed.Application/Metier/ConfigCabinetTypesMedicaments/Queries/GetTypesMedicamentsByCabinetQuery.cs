using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Queries
{
    public class GetTypesMedicamentsByCabinetQuery : IRequest<IEnumerable<TypeMedicamentDto>>
    {
        public int IdCabinet { get; set; }
        public GetTypesMedicamentsByCabinetQuery(int idCabinet) => IdCabinet = idCabinet;
    }
}
