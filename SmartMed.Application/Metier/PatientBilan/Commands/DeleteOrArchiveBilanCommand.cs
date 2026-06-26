using MediatR;

namespace SmartMed.Application.Metier.PatientBilan.Commands
{
    public enum DeleteMode
    {
        Archive,
        HardDelete
    }

    public class DeleteOrArchiveBilanCommand : IRequest<bool>
    {
        public int Id { get; }
        public DeleteMode Mode { get; }
        public string? User { get; }

        public DeleteOrArchiveBilanCommand(int id, DeleteMode mode, string? user = null)
        {
            Id = id;
            Mode = mode;
            User = user;
        }
    }
}
