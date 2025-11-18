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
    public class GetTodayFullStatusQueryHandler : IRequestHandler<GetTodayFullStatusQuery, FullDayDetailsDto>
    {
        private readonly ICabinetPlanningService _planningService;

        public GetTodayFullStatusQueryHandler(ICabinetPlanningService planningService)
        {
            _planningService = planningService;
        }

        public async Task<FullDayDetailsDto> Handle(GetTodayFullStatusQuery request, CancellationToken cancellationToken)
        {
            return await _planningService.GetTodayFullStatusAsync(request.CabinetId);
        }
    }

}
