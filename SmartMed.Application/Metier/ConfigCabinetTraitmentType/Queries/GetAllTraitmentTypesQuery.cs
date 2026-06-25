using MediatR;
using SmartMed.Application.Metier.ConfigCabinetTraitmentTypes.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Queries
{
    public class GetAllTraitmentTypesQuery
         : IRequest<IEnumerable<TraitmentTypeDto>>
    {
    }
}
