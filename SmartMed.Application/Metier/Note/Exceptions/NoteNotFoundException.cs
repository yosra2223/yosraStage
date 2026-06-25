using System;

namespace SmartMed.Application.Metier.Note.Exceptions
{
    /// <summary>
    /// Exception levée lorsqu'une note n'est pas trouvée.
    /// </summary>
    public class NoteNotFoundException : Exception
    {
        public NoteNotFoundException(int id)
            : base($"La note avec l’Id {id} est introuvable.") { }
    }

    /// <summary>
    /// Exception levée lorsqu'une tentative de création de note échoue (ex: doublon).
    /// </summary>
    public class NoteAlreadyExistsException : Exception
    {
        public NoteAlreadyExistsException(string title)
            : base($"Une note avec le titre '{title}' existe déjà.") { }
    }

    /// <summary>
    /// Exception levée lorsqu'une mise à jour échoue (ex: données invalides).
    /// </summary>
    public class InvalidNoteUpdateException : Exception
    {
        public InvalidNoteUpdateException(int id, string reason)
            : base($"Impossible de mettre à jour la note {id}. Raison : {reason}") { }
    }

    /// <summary>
    /// Exception levée lorsqu'une suppression échoue (ex: note liée à des affectations).
    /// </summary>
    public class NoteDeletionException : Exception
    {
        public NoteDeletionException(int id, string reason)
            : base($"Impossible de supprimer la note {id}. Raison : {reason}") { }
    }
}
