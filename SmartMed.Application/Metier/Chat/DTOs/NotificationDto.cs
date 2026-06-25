namespace SmartMedIA.Application.Metier.Chat.DTOs
{
    public record NotificationDto(
        long IdNotification,
        int IdMedecinDest,
        long IdMessage,
        DateTime DateNotification,
        bool IsDelivered,
        DateTime? DeliveredAt,
        bool IsReadSynced
    );
}
