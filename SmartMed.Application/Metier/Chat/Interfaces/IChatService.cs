using SmartMedIA.Application.Metier.Chat.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Chat.Interfaces
{
    public interface IChatService
    {
        // === Commands (actions) ===
        Task<long> SendMessageAsync(SendMessageDto dto);
        Task MarkMessageReadAsync(long idMessage, int idMedecinReader);
        Task DeleteMessageBySourceAsync(long idMessage, int idMedecinSource);
        Task DeleteMessageByDestAsync(long idMessage, int idMedecinDest);
        Task BlockMedecinAsync(int idMedecinSource, int idMedecinTarget, string motif);
        Task UnblockMedecinAsync(int idMedecinSource, int idMedecinTarget);

        // === Queries (lectures) ===
        Task<IEnumerable<ChatMessageDto>> GetConversationMessagesAsync(long idConversation);
        Task<IEnumerable<ChatMessageDto>> GetUnreadMessagesAsync(int idMedecinDest);
        Task<IEnumerable<NotificationDto>> GetNotificationsAsync(int idMedecinDest);
        Task<ConversationDto?> GetConversationByIdAsync(long idConversation);
    }
}
