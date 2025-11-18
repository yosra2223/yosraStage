using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Commands
{
    public record CreateSchedulePeriodCommand(
      int CabinetId,
      DateOnly StartDate,
      DateOnly EndDate,
      TimeOnly OpenTime,
      TimeOnly CloseTime
  ) : IRequest<Unit>;

}
