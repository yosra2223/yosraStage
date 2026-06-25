namespace SmartMedIA.Application.Metier.Chat.Exceptions
{
    public class ConversationNotFoundException : ChatException
    {
        public ConversationNotFoundException(long idConversation)
            : base(ChatErrorCode.ConversationNotFound, $"Conversation {idConversation} introuvable.")
        {
        }
    }
}
