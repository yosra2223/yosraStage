namespace SmartMedIA.Application.Metier.Chat.DTOs
{
    public record ChatMessageDto(
        long IdMessage,
        long IdConversation,
        int IdMedecinSource,
        int IdMedecinDest,
        string Message,
        DateTime DateEnvoi,
        bool IsRead,
        DateTime? ReadAt,
        byte DeliveryStatus,
        string? TraceId
    );
}
