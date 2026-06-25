using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConsultationPatient.Commands
{
    public record UpdateConsultationCommand(int Id, string Motif, string Conclusion) : IRequest;
}
