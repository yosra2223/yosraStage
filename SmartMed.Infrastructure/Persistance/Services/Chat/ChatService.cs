using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Chat.Interfaces;
using SmartMed.Domain.Entities.DataChat;
using SmartMed.Infrastructure.ContextChat;
using SmartMedIA.Application.Metier.Chat.DTOs;
using SmartMedIA.Application.Metier.Chat.Exceptions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMedIA.Infra.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly ChatDBContext _db;

        public ChatService(ChatDBContext db)
        {
            _db = db;
        }

        // === Commands (actions) ===

        public async Task<long> SendMessageAsync(SendMessageDto dto)
        {
            long idConversation = dto.IdConversation;

            // Vérifier si la conversation existe
            var conversation = await _db.Conversations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdConversation == dto.IdConversation);

            if (conversation == null)
            {
                // Vérifier si une conversation existe déjà entre ces deux médecins
                var existingConversation = await _db.Conversations
                    .FirstOrDefaultAsync(c =>
                        (c.IdMedecinA == dto.IdMedecinSource && c.IdMedecinB == dto.IdMedecinDest) ||
                        (c.IdMedecinA == dto.IdMedecinDest && c.IdMedecinB == dto.IdMedecinSource));

                if (existingConversation == null)
                {
                    // Créer une nouvelle conversation automatiquement
                    var newConversation = new Conversation
                    {
                        IdMedecinA = dto.IdMedecinSource,
                        IdMedecinB = dto.IdMedecinDest,
                        Sujet = "Conversation automatique",
                        DateCreation = DateTime.Now,
                        TraceId = dto.TraceId,
                        IsArchived = false
                    };

                    _db.Conversations.Add(newConversation);
                    await _db.SaveChangesAsync();

                    idConversation = newConversation.IdConversation;
                }
                else
                {
                    idConversation = existingConversation.IdConversation;
                }
            }

            // Appel de la procédure stockée pour insérer le message
            var outputIdMessage = new OutputParameter<long?>();
            await _db.Procedures.spSendMessageAsync(
                idConversation,
                dto.IdMedecinSource,
                dto.IdMedecinDest,
                dto.Message,
                dto.TraceId,
                outputIdMessage);

            if (outputIdMessage.Value == null || outputIdMessage.Value == 0)
                throw new ChatException(ChatErrorCode.DatabaseError, "Échec de l'envoi du message.");

            return outputIdMessage.Value.Value;
        }
        public async Task MarkMessageReadAsync(long idMessage, int idMedecinReader)
        {
            var outputReturnValue = new OutputParameter<int>();
            await _db.Procedures.spMarkMessageReadAsync(idMessage, idMedecinReader, outputReturnValue);
            var ret = outputReturnValue.Value;
            if (ret <= 0)
                throw new MessageNotFoundException(idMessage);
        }
        public async Task DeleteMessageBySourceAsync(long idMessage, int idMedecinSource)
        {
            var outputReturnValue = new OutputParameter<int>();
            await _db.Procedures.spDeleteMessageBySourceAsync(idMessage, idMedecinSource, outputReturnValue);

            var ret = outputReturnValue.Value;

            if (ret <= 0)
                throw new MessageNotFoundException(idMessage);
        }

        public async Task DeleteMessageByDestAsync(long idMessage, int idMedecinDest)
        {
            var outputReturnValue = new OutputParameter<int>();
            await _db.Procedures.spDeleteMessageByDestAsync(idMessage, idMedecinDest, outputReturnValue);

            var ret = outputReturnValue.Value;

            if (ret <= 0)
                throw new MessageNotFoundException(idMessage);
        }

        public async Task BlockMedecinAsync(int idMedecinSource, int idMedecinTarget, string motif)
        {
            var outputReturnValue = new OutputParameter<int>();
            await _db.Procedures.spBlockMedecinAsync(idMedecinSource, idMedecinTarget, motif, outputReturnValue);

            var ret = outputReturnValue.Value;

            if (ret <= 0)
                throw new ChatException(ChatErrorCode.ChatBlocked, $"Impossible de bloquer {idMedecinTarget}.");
        }

        public async Task UnblockMedecinAsync(int idMedecinSource, int idMedecinTarget)
        {
            var outputReturnValue = new OutputParameter<int>();
            await _db.Procedures.spUnblockMedecinAsync(idMedecinSource, idMedecinTarget, outputReturnValue);

            var ret = outputReturnValue.Value;

            if (ret <= 0)
                throw new ChatException(ChatErrorCode.DatabaseError, $"Impossible de débloquer {idMedecinTarget}.");
        }

        // === Queries (lectures) ===

        public async Task<IEnumerable<ChatMessageDto>> GetConversationMessagesAsync(long idConversation)
        {
            var messages = await _db.ChatMessages
                .AsNoTracking()
                .Where(m => m.IdConversation == idConversation)
                .Select(m => new ChatMessageDto(
                    m.IdMessage,
                    m.IdConversation,
                    m.IdMedecinSource,
                    m.IdMedecinDest,
                    m.Message,
                    m.DateEnvoi,
                    m.IsRead,
                    m.ReadAt,
                    m.DeliveryStatus,
                    m.TraceId))
                .ToListAsync();

            if (messages.Count == 0)
                throw new ConversationNotFoundException(idConversation);

            return messages;
        }

        public async Task<IEnumerable<ChatMessageDto>> GetUnreadMessagesAsync(int idMedecinDest)
        {
            var messages = await _db.ChatMessages
                .AsNoTracking()
                .Where(m => m.IdMedecinDest == idMedecinDest && !m.IsRead)
                .Select(m => new ChatMessageDto(
                    m.IdMessage,
                    m.IdConversation,
                    m.IdMedecinSource,
                    m.IdMedecinDest,
                    m.Message,
                    m.DateEnvoi,
                    m.IsRead,
                    m.ReadAt,
                    m.DeliveryStatus,
                    m.TraceId))
                .ToListAsync();

            return messages;
        }

        public async Task<IEnumerable<NotificationDto>> GetNotificationsAsync(int idMedecinDest)
        {
            var notifications = await _db.ChatNotifications
                .AsNoTracking()
                .Where(n => n.IdMedecinDest == idMedecinDest)
                .Select(n => new NotificationDto(
                    n.IdNotification,
                    n.IdMedecinDest,
                    n.IdMessage,
                    n.DateNotification,
                    n.IsDelivered,
                    n.DeliveredAt,
                    n.IsReadSynced))
                .ToListAsync();

            return notifications;
        }

        public async Task<ConversationDto?> GetConversationByIdAsync(long idConversation)
        {
            var conv = await _db.Conversations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdConversation == idConversation);

            if (conv == null)
                throw new ConversationNotFoundException(idConversation);

            return new ConversationDto(
                conv.IdConversation,
                conv.IdMedecinA,
                conv.IdMedecinB,
                conv.DateCreation,
                conv.DernierMessageId,
                conv.Sujet,
                conv.TraceId,
                conv.IsArchived);
        }
    }
}
