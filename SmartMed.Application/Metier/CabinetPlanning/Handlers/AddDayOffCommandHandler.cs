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
    public class AddDayOffCommandHandler : IRequestHandler<AddDayOffCommand, Unit>
    {
        private readonly ICabinetPlanningService _planningService;

        public AddDayOffCommandHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<Unit> Handle(AddDayOffCommand request, CancellationToken cancellationToken)
        {
            await _planningService.AddDayOffAsync(
                request.CabinetId,
                request.Date,
                request.Reason, request.Enabled);

            return Unit.Value;
        }
    }

}
