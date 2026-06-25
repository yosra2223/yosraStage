namespace SmartMed.Application.Metier.ExamenPhysique.Exceptions
{
    public class ExamenPhysiqueNotFoundException : Exception
    {
        public ExamenPhysiqueNotFoundException(int id)
            : base($"L’examen physique avec l’Id {id} est introuvable.") { }
    }
    public class InvalidExamenPhysiqueUpdateException : Exception
    {
        public InvalidExamenPhysiqueUpdateException(string message)
            : base(message) { }
    }

    public class ExamenPhysiqueDeletionException : Exception
    {
        public ExamenPhysiqueDeletionException(string message)
            : base(message) { }
    }
   
}
