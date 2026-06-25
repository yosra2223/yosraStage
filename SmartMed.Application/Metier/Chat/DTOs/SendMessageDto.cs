namespace SmartMedIA.Application.Metier.Chat.DTOs
{
    public record SendMessageDto(
        long IdConversation,
        int IdMedecinSource,
        int IdMedecinDest,
        string Message,
        string? TraceId = null
    );
}
