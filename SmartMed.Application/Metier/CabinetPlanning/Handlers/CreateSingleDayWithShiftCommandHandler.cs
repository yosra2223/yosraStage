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
    public class CreateSingleDayWithShiftCommandHandler : IRequestHandler<CreateSingleDayWithShiftCommand, Unit>
    {
        private readonly ICabinetPlanningService _planningService;

        public CreateSingleDayWithShiftCommandHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<Unit> Handle(CreateSingleDayWithShiftCommand request, CancellationToken cancellationToken)
        {
            await _planningService.CreateSingleDayWithShiftAsync(
                request.CabinetId,
                request.Date,
                request.OpenTime,
                request.CloseTime);

            return Unit.Value;
        }
    }

}
