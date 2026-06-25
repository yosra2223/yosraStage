namespace SmartMedIA.Application.Metier.Chat.Exceptions
{
    public class UnauthorizedChatActionException : ChatException
    {
        public UnauthorizedChatActionException(string action)
            : base(ChatErrorCode.UnauthorizedAction, $"Action non autorisée : {action}.")
        {
        }
    }
}
