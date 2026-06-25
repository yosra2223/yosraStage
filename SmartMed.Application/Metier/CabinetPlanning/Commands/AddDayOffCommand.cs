using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Commands
{
    public record AddDayOffCommand(
        int CabinetId,
        DateOnly Date,
        string Reason,
        bool Enabled
    ) : IRequest<Unit>;

}
