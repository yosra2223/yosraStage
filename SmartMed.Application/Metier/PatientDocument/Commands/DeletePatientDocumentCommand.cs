using MediatR;

namespace SmartMed.Application.Metier.PatientDocument.Commands
{
    using MediatR;

    public class DeletePatientDocumentCommand : IRequest<Unit>
    {
        public int Id { get; set; }
    
    public DeletePatientDocumentCommand(int id)
        {
            Id = id;
        }
    }
}

