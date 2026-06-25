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
    public class CreateAnnualShiftConfigurationCommandHandler : IRequestHandler<CreateAnnualShiftConfigurationCommand, Unit>
    {
        private readonly ICabinetPlanningService _planningService;

        public CreateAnnualShiftConfigurationCommandHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<Unit> Handle(CreateAnnualShiftConfigurationCommand request, CancellationToken cancellationToken)
        {
            await _planningService.CreateAnnualShiftConfigurationAsync(
                request.CabinetId,
                request.Year,
                request.OpenTime,
                request.CloseTime);

            return Unit.Value;
        }
    }

}
