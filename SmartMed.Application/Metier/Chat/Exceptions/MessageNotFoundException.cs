namespace SmartMedIA.Application.Metier.Chat.Exceptions
{
    public class MessageNotFoundException : ChatException
    {
        public MessageNotFoundException(long idMessage)
            : base(ChatErrorCode.MessageNotFound, $"Message {idMessage} introuvable.")
        {
        }
    }
}
