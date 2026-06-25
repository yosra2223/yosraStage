using MediatR;
using SmartMed.Application.Metier.Cabinets.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Cabinets.Queries
{
    public class GetAllCabinetsQuery : IRequest<List<CabinetDto>> { }

}
