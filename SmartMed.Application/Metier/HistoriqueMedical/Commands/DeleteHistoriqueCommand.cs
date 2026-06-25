using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.HistoriqueMedical.Commands
{
    using MediatR;

    namespace SmartMed.Application.Metier.HistoriqueMedical.Commands
    {
       
            public class DeleteHistoriqueCommand : IRequest<Unit>
            {
                public int Id { get; set; }
            }
        }

    }


