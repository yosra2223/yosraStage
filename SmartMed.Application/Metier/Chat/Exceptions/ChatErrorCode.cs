namespace SmartMedIA.Application.Metier.Chat.Exceptions
{
    public enum ChatErrorCode
    {
        None = 0,
        ConversationNotFound = 1,
        MessageNotFound = 2,
        ChatBlocked = 3,
        UnauthorizedAction = 4,
        ValidationFailed = 5,
        DatabaseError = 6,
        MessageAlreadyRead = 7
    }
}
