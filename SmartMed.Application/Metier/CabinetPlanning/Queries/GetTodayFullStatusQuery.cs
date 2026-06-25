using MediatR;
using SmartMed.Application.Metier.CabinetPlanning.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Queries
{
    public record GetTodayFullStatusQuery(int CabinetId) : IRequest<FullDayDetailsDto>;

}
