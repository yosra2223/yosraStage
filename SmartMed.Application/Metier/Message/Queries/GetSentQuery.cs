using MediatR;
using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Queries
{
    public record GetSentQuery(int IdExpediteur) : IRequest<IEnumerable<GeneralMessage>>;

}
