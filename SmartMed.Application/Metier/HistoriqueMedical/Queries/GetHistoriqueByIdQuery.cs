using MediatR;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.Queries
{
    public class GetHistoriqueByIdQuery : IRequest<GeneralPatientHistoriqueMedical>
    {
        public int Id { get; set; }
    }
}
