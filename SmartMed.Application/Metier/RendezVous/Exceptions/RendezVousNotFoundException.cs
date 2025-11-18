

namespace SmartMed.Application.Metier.RendezVous.Exceptions
{
    public class RendezVousNotFoundException : Exception
    {
        public int RendezVousId { get; }

        public RendezVousNotFoundException(int id)
            : base($"Aucun rendez-vous trouvé avec l'ID {id}")
        {
            RendezVousId = id;
        }
    }
}
