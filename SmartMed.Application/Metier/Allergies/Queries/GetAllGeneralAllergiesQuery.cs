using MediatR;
using SmartMed.Application.Metier.Allergies.DTOs;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Allergies.Queries
{
    public record GetAllGeneralAllergiesQuery(bool IncludeArchived) : IRequest<IReadOnlyList<GeneralAllergyDto>>;
}
