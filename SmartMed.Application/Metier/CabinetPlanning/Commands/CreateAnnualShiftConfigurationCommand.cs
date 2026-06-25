using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Commands
{
    public record CreateAnnualShiftConfigurationCommand(
        int CabinetId,
        int Year,
        TimeOnly OpenTime,
        TimeOnly CloseTime
    ) : IRequest<Unit>;

}
