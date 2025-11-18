using MediatR;
using SmartMed.Application.Metier.CabinetPlanning.DTOs;
using SmartMed.Application.Metier.CabinetPlanning.Interfaces;
using SmartMed.Application.Metier.CabinetPlanning.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Handlers
{
    public class GetCabinetCalendarQueryHandler : IRequestHandler<GetCabinetCalendarQuery, List<CabinetCalendarDto>>
    {
        private readonly ICabinetPlanningService _planningService;

        public GetCabinetCalendarQueryHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<List<CabinetCalendarDto>> Handle(GetCabinetCalendarQuery request, CancellationToken cancellationToken)
        {
            return await _planningService.GetCabinetCalendarAsync(
                request.CabinetId,
                request.StartDate,
                request.EndDate,
                request.Month,
                request.Year);
        }
    }

}
