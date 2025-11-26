using MediatR;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Queries
{
    public record GetInboxQuery(int IdDestinataire, string? Statut = null, string? Priorite = null)
      : IRequest<IEnumerable<GeneralMessage>>;

}
