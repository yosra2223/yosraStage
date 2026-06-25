namespace SmartMedIA.Application.Metier.Chat.Exceptions
{
    public class ChatBlockedException : ChatException
    {
        public ChatBlockedException(int idMedecinSource, int idMedecinTarget)
            : base(ChatErrorCode.ChatBlocked, $"Le médecin {idMedecinSource} est bloqué par {idMedecinTarget}.")
        {
        }
    }
}
