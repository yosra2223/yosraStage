using MediatR;
using System.ComponentModel.DataAnnotations;

namespace SmartMed.Application.Metier.CabinetPlanning.Commands
{
    public record CreateWeekendShiftsForYearCommand(
        int CabinetId,
        int Year,
        TimeOnly OpenTime,
        TimeOnly CloseTime,

        [Required]
        [RegularExpression("Samedi|Dimanche", ErrorMessage = "Le nom du jour doit être 'Samedi' ou 'Dimanche'.")]
        string DayName,

        bool repos

    ) : IRequest<Unit>;
}
