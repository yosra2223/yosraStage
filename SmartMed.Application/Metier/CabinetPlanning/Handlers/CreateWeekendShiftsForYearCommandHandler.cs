using MediatR;
using SmartMed.Application.Metier.CabinetPlanning.Commands;
using SmartMed.Application.Metier.CabinetPlanning.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Handlers
{
    public class CreateWeekendShiftsForYearCommandHandler : IRequestHandler<CreateWeekendShiftsForYearCommand, Unit>
    {
        private readonly ICabinetPlanningService _planningService;

        public CreateWeekendShiftsForYearCommandHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<Unit> Handle(CreateWeekendShiftsForYearCommand request, CancellationToken cancellationToken)
        {
            await _planningService.CreateWeekendShiftsForYearAsync(
                request.CabinetId,
                request.Year,
                request.OpenTime,
                request.CloseTime,
                request.DayName,
                request.repos
            );

            return Unit.Value;
        }
    }
}
