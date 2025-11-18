using SmartMed.Application.Metier.CabinetPlanning.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.CabinetPlanning.Interfaces
{
    public interface ICabinetPlanningService
    {
        Task CreateSchedulePeriodAsync(int cabinetId, DateOnly startDate, DateOnly endDate, TimeOnly openTime, TimeOnly closeTime);
        Task CreateSingleDayWithShiftAsync(int cabinetId, DateOnly date, TimeOnly openTime, TimeOnly closeTime);
        Task AddDayOffAsync(int cabinetId, DateOnly date, string reason, bool enabled);
        Task<FullDayDetailsDto> GetTodayFullStatusAsync(int cabinetId);
        Task<List<CabinetCalendarDto>> GetCabinetCalendarAsync(int cabinetId, DateOnly? startDate, DateOnly? endDate, int? month, int? year);
        Task CreateWeekendShiftsForYearAsync(int cabinetId, int year, TimeOnly openTime, TimeOnly closeTime, string dayname, bool repos);
        Task CreateAnnualShiftConfigurationAsync(int cabinetId, int year, TimeOnly openTime, TimeOnly closeTime);
    }
}
