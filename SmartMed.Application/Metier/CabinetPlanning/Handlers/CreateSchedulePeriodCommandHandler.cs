using MediatR;
using SmartMed.Application.Metier.CabinetPlanning.Commands;
using SmartMed.Application.Metier.CabinetPlanning.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Handlers
{
    public class CreateSchedulePeriodCommandHandler : IRequestHandler<CreateSchedulePeriodCommand, Unit>
    {
        private readonly ICabinetPlanningService _planningService;

        public CreateSchedulePeriodCommandHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<Unit> Handle(CreateSchedulePeriodCommand request, CancellationToken cancellationToken)
        {
            await _planningService.CreateSchedulePeriodAsync(
                request.CabinetId,
                request.StartDate,
                request.EndDate,
                request.OpenTime,
                request.CloseTime);

            return Unit.Value;
        }
    }

}
