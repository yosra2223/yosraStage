using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.CabinetPlanning.DTOs;
using SmartMed.Application.Metier.CabinetPlanning.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class CabinetPlanningService : ICabinetPlanningService
    {
        private readonly SmartMedDbContext _context;
        public CabinetPlanningService(SmartMedDbContext context)
        {
            _context = context;
        }
        public async Task CreateSchedulePeriodAsync(int cabinetId, DateOnly startDate, DateOnly endDate, TimeOnly openTime, TimeOnly closeTime)
        {
            if (startDate > endDate)
                throw new ArgumentException("La date de début doit être antérieure ou égale à la date de fin.");

            var duration = (closeTime - openTime).TotalMinutes;
            if (duration < 1 || duration > 720)
                throw new InvalidOperationException($"Durée du shift invalide : {duration} minutes. Elle doit être comprise entre 1 et 720 minutes.");

            var dayOffs = await _context.ConfigDayOffs
                .Where(d => d.IdCabinet == cabinetId && d.Enabled && d.DayOff >= startDate && d.DayOff <= endDate)
                .Select(d => d.DayOff)
                .ToHashSetAsync();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var dayOfWeek = date.DayOfWeek;
                if (dayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || dayOffs.Contains(date))
                    continue;

                var shift = await _context.ConfigShifts
                    .FirstOrDefaultAsync(s => s.IdCabinet == cabinetId && s.StartDate == date && s.EndDate == date);
                if (shift == null)
                {
                    shift = new ConfigShift
                    {
                        OpenTime = openTime,
                        CloseTime = closeTime,
                        IdCabinet = cabinetId,
                        StartDate = date,
                        EndDate = date
                    };
                    _context.ConfigShifts.Add(shift);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    shift.OpenTime = openTime;
                    shift.CloseTime = closeTime;
                    _context.ConfigShifts.Update(shift);
                    await _context.SaveChangesAsync();
                }
                var dayName = dayOfWeek switch
                {
                    DayOfWeek.Monday => "Lundi",
                    DayOfWeek.Tuesday => "Mardi",
                    DayOfWeek.Wednesday => "Mercredi",
                    DayOfWeek.Thursday => "Jeudi",
                    DayOfWeek.Friday => "Vendredi",
                    _ => "Inconnu"
                };

                var day = await _context.ConfigDays
                    .FirstOrDefaultAsync(d => d.IdCabinet == cabinetId && d.StartDate == date && d.EndDate == date);

                if (day == null)
                {
                    day = new ConfigDay
                    {
                        DayName = dayName,
                        IdShift1 = shift.Id,
                        IdShift2 = shift.Id,
                        IdCabinet = cabinetId,
                        StartDate = date,
                        EndDate = date
                    };
                    _context.ConfigDays.Add(day);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    day.DayName = dayName;
                    day.IdShift1 = shift.Id;
                    day.IdShift2 = shift.Id;
                    _context.ConfigDays.Update(day);
                    await _context.SaveChangesAsync();
                }
                var schedule = await _context.ConfigSchedules
                    .FirstOrDefaultAsync(s => s.IdCabinet == cabinetId && s.StartDate == date && s.EndDate == date);

                if (schedule == null)
                {
                    schedule = new ConfigSchedule
                    {
                        Label = $"Planning {date:yyyy-MM-dd}",
                        IdCabinet = cabinetId,
                        Enabled = true,
                        StartDate = date,
                        EndDate = date
                    };
                    _context.ConfigSchedules.Add(schedule);
                    await _context.SaveChangesAsync();
                }
                switch (dayOfWeek)
                {
                    case DayOfWeek.Monday: schedule.Day2 = day.Id; break;
                    case DayOfWeek.Tuesday: schedule.Day3 = day.Id; break;
                    case DayOfWeek.Wednesday: schedule.Day4 = day.Id; break;
                    case DayOfWeek.Thursday: schedule.Day5 = day.Id; break;
                    case DayOfWeek.Friday: schedule.Day6 = day.Id; break;
                }

                _context.ConfigSchedules.Update(schedule);
                await _context.SaveChangesAsync();
            }
        }
        public async Task CreateSingleDayWithShiftAsync(int cabinetId, DateOnly date, TimeOnly openTime, TimeOnly closeTime)
        {
            // 1. Créer le shift
            var shift = new ConfigShift
            {
                OpenTime = openTime,
                CloseTime = closeTime,
                IdCabinet = cabinetId,
                StartDate = date,
                EndDate = date
            };
            _context.ConfigShifts.Add(shift);
            await _context.SaveChangesAsync();

            // 2. Créer le jour
            var dayName = date.DayOfWeek switch
            {
                DayOfWeek.Monday => "Lundi",
                DayOfWeek.Tuesday => "Mardi",
                DayOfWeek.Wednesday => "Mercredi",
                DayOfWeek.Thursday => "Jeudi",
                DayOfWeek.Friday => "Vendredi",
                DayOfWeek.Saturday => "Samedi",
                DayOfWeek.Sunday => "Dimanche",
                _ => "Inconnu"
            };

            var day = new ConfigDay
            {
                DayName = dayName,
                IdShift1 = shift.Id,
                IdShift2 = shift.Id,
                IdCabinet = cabinetId,
                StartDate = date,
                EndDate = date
            };
            _context.ConfigDays.Add(day);
            await _context.SaveChangesAsync();

            // 3. Instancier dans ScheduleCalendar
            var schedule = await _context.ConfigSchedules
                .Where(s => s.IdCabinet == cabinetId && s.StartDate <= date && s.EndDate >= date)
                .OrderBy(s => s.Id)
                .FirstOrDefaultAsync();

            if (schedule != null)
            {
                var calendarEntry = new ScheduleCalendar
                {
                    IdCabinet = cabinetId,
                    Date = date,
                    IdSchedule = schedule.Id,
                    IdDay = day.Id
                };
                _context.ScheduleCalendars.Add(calendarEntry);
                await _context.SaveChangesAsync();
            }

            // 4. Vérifier si le jour est férié
            var dayOff = await _context.ConfigDayOffs
                .FirstOrDefaultAsync(d => d.IdCabinet == cabinetId && d.DayOff == date);

            if (dayOff != null)
            {
                dayOff.Reason = dayOff.Reason;
                dayOff.Enabled = true;
                dayOff.IdSchedule = schedule.Id;
                _context.ConfigDayOffs.Update(dayOff);
                await _context.SaveChangesAsync();
            }

        }

        public async Task CreateAnnualShiftConfigurationAsync(int cabinetId, int year, TimeOnly openTime, TimeOnly closeTime)
        {
            var startDate = new DateOnly(year, 1, 1);
            var endDate = new DateOnly(year, 12, 31);

            await CreateSchedulePeriodAsync(cabinetId, startDate, endDate, openTime, closeTime);
        }


        public async Task<FullDayDetailsDto> GetTodayFullStatusAsync(int cabinetId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // 1. Vérifier fermeture ou ouverture exceptionnelle
            var dayOff = await _context.ConfigDayOffs
                .FirstOrDefaultAsync(d => d.IdCabinet == cabinetId && d.DayOff == today);

            if (dayOff != null)
            {
                var shift = await _context.ConfigShifts
                    .FirstOrDefaultAsync(s => s.StartDate == today && s.EndDate == today && s.IdCabinet == cabinetId);

                if (dayOff.Enabled == true)
                {
                    // Ouverture exceptionnelle
                    return new FullDayDetailsDto
                    {
                        Date = today,
                        Statut = "Ouvert",
                        Reason = dayOff.Reason,
                        OpenTime = shift?.OpenTime,
                        CloseTime = shift?.CloseTime
                    };
                }
                else
                {   // Fermeture normale
                    return new FullDayDetailsDto
                    {
                        Date = today,
                        Statut = "Fermé",
                        Reason = dayOff.Reason,
                    };

                }
                  
            }

            // 2. Vérifier si une ligne existe dans ScheduleCalendar
            var calendarEntry = await _context.ScheduleCalendars
                .FirstOrDefaultAsync(sc => sc.IdCabinet == cabinetId && sc.Date == today);

            if (calendarEntry == null)
            {
                // 3. Tenter de générer dynamiquement
                var schedule = await _context.ConfigSchedules
                    .FirstOrDefaultAsync(s =>
                        s.IdCabinet == cabinetId &&
                        s.StartDate <= today &&
                        s.EndDate >= today &&
                        s.Enabled);

                if (schedule != null)
                {
                    int? dayId = today.DayOfWeek switch
                    {
                        DayOfWeek.Sunday => schedule.Day1,
                        DayOfWeek.Monday => schedule.Day2,
                        DayOfWeek.Tuesday => schedule.Day3,
                        DayOfWeek.Wednesday => schedule.Day4,
                        DayOfWeek.Thursday => schedule.Day5,
                        DayOfWeek.Friday => schedule.Day6,
                        DayOfWeek.Saturday => schedule.Day7,
                        _ => null
                    };

                    if (dayId.HasValue)
                    {
                        var day = await _context.ConfigDays
                            .FirstOrDefaultAsync(d => d.Id == dayId.Value && d.IdCabinet == cabinetId);

                        if (day != null)
                        {
                            calendarEntry = new ScheduleCalendar
                            {
                                IdCabinet = cabinetId,
                                Date = today,
                                IdSchedule = schedule.Id,
                                IdDay = day.Id
                            };

                            _context.ScheduleCalendars.Add(calendarEntry);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
            }

            // 4. Charger les données du jour (après insertion éventuelle)
            var result = await (
                from sc in _context.ScheduleCalendars
                join d in _context.ConfigDays on sc.IdDay equals d.Id
                join s in _context.ConfigShifts on d.IdShift1 equals s.Id
                join sched in _context.ConfigSchedules on sc.IdSchedule equals sched.Id into schedJoin
                from sched in schedJoin.DefaultIfEmpty()
                where sc.IdCabinet == cabinetId && sc.Date == today
                select new FullDayDetailsDto
                {
                    Date = today,
                    Statut = "Ouvert",
                    DayName = d.DayName,
                    OpenTime = s.OpenTime,
                    CloseTime = s.CloseTime,
                    ScheduleLabel = sched.Label,
                    ScheduleStart = sched.StartDate,
                    ScheduleEnd = sched.EndDate
                }
            ).FirstOrDefaultAsync();

            // 5. Fallback si aucune donnée
            return result ?? new FullDayDetailsDto
            {
                Date = today,
                Statut = "Inconnu",
                Reason = "Aucune donnée trouvée pour aujourd’hui"
            };
        }

        public async Task<List<CabinetCalendarDto>> GetCabinetCalendarAsync(
        int cabinetId,DateOnly? startDate,DateOnly? endDate,int? month,int? year)
        {
            // 1. Déterminer la période demandée
            DateOnly start;
            DateOnly end;
            if (year.HasValue && month.HasValue && startDate.HasValue && endDate.HasValue)
            {
                var expectedStart = new DateOnly(year.Value, month.Value, 1);
                var expectedEnd = expectedStart.AddMonths(1).AddDays(-1);

                if (startDate.Value != expectedStart || endDate.Value != expectedEnd)
                    throw new ArgumentException("Les dates ne correspondent pas au mois et à l’année spécifiés.");

                start = startDate.Value;
                end = endDate.Value;
            }
            else if (year.HasValue && month.HasValue)
            {
                start = new DateOnly(year.Value, month.Value, 1);
                end = start.AddMonths(1).AddDays(-1);
            }
            else if (year.HasValue)
            {
                start = new DateOnly(year.Value, 1, 1);
                end = new DateOnly(year.Value, 12, 31);
            }
            else if (startDate.HasValue && endDate.HasValue)
            {
                start = startDate.Value;
                end = endDate.Value;
            }
            else
            {
                throw new ArgumentException("Paramètres insuffisants. Fournir soit (year), soit (year + month), soit (startDate + endDate).");
            }

            // 2. Précharger les fermetures
            var dayOffs = await _context.ConfigDayOffs.Where(d => d.IdCabinet == cabinetId).ToListAsync();

            // 3. Précharger les plannings actifs
            var schedules = await _context.ConfigSchedules
                .Where(s => s.IdCabinet == cabinetId && s.Enabled && s.StartDate <= end && s.EndDate >= start)
                .ToListAsync();

            // 4. Précharger les jours et shifts
            var days = await _context.ConfigDays
                .Where(d => d.IdCabinet == cabinetId && d.StartDate >= start && d.EndDate <= end)
                .ToListAsync();

            var shiftIds = days.Select(d => d.IdShift1).Distinct().ToList();
            var shifts = await _context.ConfigShifts
                .Where(s => shiftIds.Contains(s.Id))
                .ToListAsync();

            // 5. Générer le calendrier
            var result = new List<CabinetCalendarDto>();

            for (var date = start; date <= end; date = date.AddDays(1))
            {
                var dayName = date.DayOfWeek switch
                {
                    DayOfWeek.Monday => "Lundi",
                    DayOfWeek.Tuesday => "Mardi",
                    DayOfWeek.Wednesday => "Mercredi",
                    DayOfWeek.Thursday => "Jeudi",
                    DayOfWeek.Friday => "Vendredi",
                    DayOfWeek.Saturday => "Samedi",
                    DayOfWeek.Sunday => "Dimanche",
                    _ => "Inconnu"
                };
                // A. Fermeture ou ouverture exceptionnelle
                var dayOff = dayOffs.FirstOrDefault(d => d.DayOff == date);
                if (dayOff != null)
                {
                    var shiftOff = shifts.FirstOrDefault(s => s.StartDate == date && s.EndDate == date && s.IdCabinet == cabinetId);

                    if (dayOff.Enabled == true)
                    {
                        // Ouverture exceptionnelle
                        result.Add(new CabinetCalendarDto
                        {
                            Date = date,
                            DayName = dayName,
                            Statut = "Ouvert",
                            Reason = dayOff.Reason,
                            OpenTime = shiftOff?.OpenTime,
                            CloseTime = shiftOff?.CloseTime
                        });
                    }
                    else
                    {
                        result.Add(new CabinetCalendarDto
                        {
                            Date = date,
                            DayName = dayName,
                            Statut = "Fermé",
                            Reason = dayOff.Reason,
                        });
                    }

                    continue;
                }

                // B. Planning actif
                var schedule = schedules.FirstOrDefault(s => s.StartDate <= date && s.EndDate >= date);
                if (schedule == null)
                {
                    result.Add(new CabinetCalendarDto
                    {
                        Date = date,
                        DayName = dayName,
                        Statut = "Inconnu",
                        Reason = "Aucun planning actif"
                    });
                    continue;
                }
                // C. Récupérer le jour selon le jour de semaine
                int? dayId = date.DayOfWeek switch
                {
                    DayOfWeek.Sunday => schedule.Day1,
                    DayOfWeek.Monday => schedule.Day2,
                    DayOfWeek.Tuesday => schedule.Day3,
                    DayOfWeek.Wednesday => schedule.Day4,
                    DayOfWeek.Thursday => schedule.Day5,
                    DayOfWeek.Friday => schedule.Day6,
                    DayOfWeek.Saturday => schedule.Day7,
                    _ => null
                };
                if (dayId == null)
                {
                    result.Add(new CabinetCalendarDto
                    {
                        Date = date,
                        DayName = dayName,
                        Statut = "Inconnu",
                        Reason = "Jour non défini dans le planning"
                    });
                    continue;
                }
                var day = days.FirstOrDefault(d => d.Id == dayId);
                if (day == null)
                {
                    result.Add(new CabinetCalendarDto
                    {
                        Date = date,
                        DayName = dayName,
                        Statut = "Inconnu",
                        Reason = "Jour introuvable"
                    });
                    continue;
                }
                var shift = shifts.FirstOrDefault(s => s.Id == day.IdShift1);
                if (shift == null)
                {
                    result.Add(new CabinetCalendarDto
                    {
                        Date = date,
                        DayName = dayName,
                        Statut = "Inconnu",
                        Reason = "Shift introuvable"
                    });
                    continue;
                }
                // D. Jour valide
                result.Add(new CabinetCalendarDto
                {
                    Date = date,
                    DayName = dayName,
                    OpenTime = shift.OpenTime,
                    CloseTime = shift.CloseTime,
                    Statut = "Ouvert"
                    
                });
            }

            return result;
        }
        public async Task CreateWeekendShiftsForYearAsync(int cabinetId, int year, TimeOnly openTime, TimeOnly closeTime, string dayname, bool repos)
        {
            var startDate = new DateOnly(year, 1, 1);
            var endDate = new DateOnly(year, 12, 31);

            var normalizedDay = dayname.Trim().ToUpperInvariant();
            DayOfWeek targetDay = normalizedDay switch
            {
                "SAMEDI" => DayOfWeek.Saturday,
                "DIMANCHE" => DayOfWeek.Sunday,
                _ => throw new ArgumentException("Le jour spécifié doit être 'Samedi' ou 'Dimanche'.", nameof(dayname))
            };

            for (var currentDate = startDate; currentDate <= endDate; currentDate = currentDate.AddDays(1))
            {
                if (currentDate.DayOfWeek != targetDay)
                    continue;

                var shift = await _context.ConfigShifts
                    .FirstOrDefaultAsync(s => s.IdCabinet == cabinetId && s.StartDate == currentDate && s.EndDate == currentDate);

                if (shift == null)
                {
                    shift = new ConfigShift
                    {
                        OpenTime =  openTime,
                        CloseTime = closeTime,
                        IdCabinet = cabinetId,
                        StartDate = currentDate,
                        EndDate = currentDate
                    };
                    _context.ConfigShifts.Add(shift);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    shift.OpenTime = openTime;
                    shift.CloseTime = closeTime;
                    _context.ConfigShifts.Update(shift);
                    await _context.SaveChangesAsync();
                }

                var dayName = targetDay == DayOfWeek.Saturday ? "Samedi" : "Dimanche";

                var day = await _context.ConfigDays
                    .FirstOrDefaultAsync(d => d.IdCabinet == cabinetId && d.StartDate == currentDate && d.EndDate == currentDate);

                if (day == null)
                {
                    day = new ConfigDay
                    {
                        DayName = dayName,
                        IdShift1 = shift.Id,
                        IdShift2 = shift.Id,
                        IdCabinet = cabinetId,
                        StartDate = currentDate,
                        EndDate = currentDate
                    };
                    _context.ConfigDays.Add(day);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    day.DayName = dayName;
                    day.IdShift1 = shift.Id;
                    day.IdShift2 = shift.Id;
                    _context.ConfigDays.Update(day);
                    await _context.SaveChangesAsync();
                }

                var schedule = await _context.ConfigSchedules
                    .FirstOrDefaultAsync(s => s.IdCabinet == cabinetId && s.StartDate == currentDate && s.EndDate == currentDate);

                if (schedule == null)
                {
                    schedule = new ConfigSchedule
                    {
                        Label = $"Planning {currentDate:yyyy-MM-dd}",
                        IdCabinet = cabinetId,
                        Enabled = true,
                        StartDate = currentDate,
                        EndDate = currentDate
                    };
                    _context.ConfigSchedules.Add(schedule);
                    await _context.SaveChangesAsync();
                }

                if (targetDay == DayOfWeek.Saturday)
                    schedule.Day7 = day.Id;
                else if (targetDay == DayOfWeek.Sunday)
                    schedule.Day1 = day.Id;

                _context.ConfigSchedules.Update(schedule);
                await _context.SaveChangesAsync();
            }
        }
        public async Task AddDayOffAsync(int cabinetId, DateOnly date, string reason, bool enabled)
        {
            // 1. Chercher le planning actif couvrant ce jour
            var schedule = await _context.ConfigSchedules
                .FirstOrDefaultAsync(s =>
                    s.IdCabinet == cabinetId &&
                    s.Enabled &&
                    s.StartDate <= date &&
                    s.EndDate >= date);
            // 2. Vérifier si le jour férié existe déjà
            var existing = await _context.ConfigDayOffs
                .FirstOrDefaultAsync(d => d.IdCabinet == cabinetId && d.DayOff == date);
            if (existing != null)
            {
                existing.Reason = reason;
                existing.Enabled = enabled;
                existing.IdSchedule = schedule.Id;
                _context.ConfigDayOffs.Update(existing);
            }
            else
            {
                var dayOff = new ConfigDayOff
                {
                    DayOff = date,
                    Yearly = false,
                    Enabled = enabled,
                    IdCabinet = cabinetId,
                    Reason = reason,
                    IdSchedule = schedule.Id
                };
                _context.ConfigDayOffs.Add(dayOff);
            }
            // 3. Supprimer le jour du planning si présent
            if (schedule != null)
            {
                switch (date.DayOfWeek)
                {
                    case DayOfWeek.Monday: schedule.Day2 = null; break;
                    case DayOfWeek.Tuesday: schedule.Day3 = null; break;
                    case DayOfWeek.Wednesday: schedule.Day4 = null; break;
                    case DayOfWeek.Thursday: schedule.Day5 = null; break;
                    case DayOfWeek.Friday: schedule.Day6 = null; break;
                    case DayOfWeek.Saturday: schedule.Day7 = null; break;
                    case DayOfWeek.Sunday: schedule.Day1 = null; break;
                }

                _context.ConfigSchedules.Update(schedule);
            }
            await _context.SaveChangesAsync();
        }
    }
}
