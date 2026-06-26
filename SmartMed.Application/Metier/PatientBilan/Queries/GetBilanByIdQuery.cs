using MediatR;
using SmartMed.Application.Metier.PatientBilan.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientBilan.Queries
{
    // Query : récupérer un bilan par Id
    public record GetBilanByIdQuery(int Id) : IRequest<PatientBilanDto?>;
}
