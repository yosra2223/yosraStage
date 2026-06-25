using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTypesMedicaments.Queries
{
    public class GetTypeMedicamentByIdQuery : IRequest<TypeMedicamentDto>
    {
        public int Id { get; set; }
        public GetTypeMedicamentByIdQuery(int id) => Id = id;
    }
}
