using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Queries
{
    public class GetTraitmentTypeByIdQuery
        : IRequest<TraitmentTypeDto>
    {
        public int Id { get; set; }
        public GetTraitmentTypeByIdQuery(int id) => Id = id;
    }
}
