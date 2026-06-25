
using MediatR;
namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Commands
{


    public record UpdateHistoriqueCommand(int Id, DateOnly DateDebut, DateOnly? DateFin) : IRequest<Unit>; // ✅ bien préciser Unit

}
