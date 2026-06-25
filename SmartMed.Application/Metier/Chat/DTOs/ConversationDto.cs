namespace SmartMedIA.Application.Metier.Chat.DTOs
{
    public record ConversationDto(
        long IdConversation,
        int IdMedecinA,
        int IdMedecinB,
        DateTime DateCreation,
        long? DernierMessageId,
        string? Sujet,
        string? TraceId,
        bool IsArchived
    );
}
