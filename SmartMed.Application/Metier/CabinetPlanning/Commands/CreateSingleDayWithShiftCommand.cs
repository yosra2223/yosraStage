using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Commands
{
    public record CreateSingleDayWithShiftCommand(
       int CabinetId,
       DateOnly Date,
       TimeOnly OpenTime,
       TimeOnly CloseTime
   ) : IRequest<Unit>;

}
