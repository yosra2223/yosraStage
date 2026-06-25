using Microsoft.EntityFrameworkCore;
using SmartMed.Application.Metier.Message.DTOs;
using SmartMed.Application.Metier.Message.Exceptions;
using SmartMed.Application.Metier.Message.Interfaces;
using SmartMed.Domain.Entities.DataMetier;
using SmartMed.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMed.Infrastructure.Persistance.Services
{
    public class MessageService : IMessageService
    {
        private readonly SmartMedDbContext _context;

        public MessageService(SmartMedDbContext context)
        {
            _context = context;
        }

        // Envoi d’un message avec ou sans pièces jointes
        public async Task<GeneralMessage> SendMessageAsync(GeneralMessage message, IEnumerable<GeneralMessageAttachment>? attachments = null)
        {
            message.DateEnvoi = DateTime.Now;
            message.StatutLecture = "NonLu";

            _context.GeneralMessages.Add(message);
            await _context.SaveChangesAsync();

            if (attachments != null)
            {
                foreach (var att in attachments)
                {
                    att.IdMessage = message.Id;
                    att.DateAjout = DateTime.Now;
                    _context.GeneralMessageAttachments.Add(att);
                }
                await _context.SaveChangesAsync();
            }

            return message;
        }

        // Lecture d’un message avec ses pièces jointes
        public async Task<GeneralMessage?> GetMessageByIdAsync(int id)
        {
            var message = await _context.GeneralMessages
                .Include(m => m.LienConsultationNavigation)
                .Include(m => m.LienPatientNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null)
                throw new MessageException(MessageErrorCode.MessageNotFound, $"Message {id} introuvable.");

            // Charger les pièces jointes séparément
            var attachments = await _context.GeneralMessageAttachments
                .Where(a => a.IdMessage == id)
                .ToListAsync();

            // DTO mapping si nécessaire
            return message;
        }

        // Inbox (messages reçus)
        public async Task<IEnumerable<GeneralMessage>> GetInboxAsync(int idDestinataire, string? statut = null, string? priorite = null)
        {
            var query = _context.GeneralMessages.Where(m => m.IdDestinataire == idDestinataire);

            if (!string.IsNullOrEmpty(statut))
                query = query.Where(m => m.StatutLecture == statut);

            if (!string.IsNullOrEmpty(priorite))
                query = query.Where(m => m.Priorite == priorite);

            return await query.OrderByDescending(m => m.DateEnvoi).ToListAsync();
        }

        // Sent (messages envoyés)
        public async Task<IEnumerable<GeneralMessage>> GetSentAsync(int idExpediteur)
        {
            return await _context.GeneralMessages
                .Where(m => m.IdExpediteur == idExpediteur)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();
        }

        // Marquer comme lu
        public async Task<bool> MarkAsReadAsync(int id)
        {
            var message = await _context.GeneralMessages.FindAsync(id);
            if (message == null)
                throw new MessageException(MessageErrorCode.MessageNotFound, $"Message {id} introuvable.");

            if (message.StatutLecture == "Lu")
                throw new MessageException(MessageErrorCode.MessageAlreadyRead, $"Message {id} déjà marqué comme lu.");

            message.StatutLecture = "Lu";
            message.DateLecture = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        // Ajouter une pièce jointe
        public async Task<GeneralMessageAttachment> AddAttachmentAsync(int idMessage, GeneralMessageAttachment attachment)
        {
            var message = await _context.GeneralMessages.FindAsync(idMessage);
            if (message == null)
                throw new MessageException(MessageErrorCode.MessageNotFound, $"Message {idMessage} introuvable.");

            attachment.IdMessage = idMessage;
            attachment.DateAjout = DateTime.Now;

            _context.GeneralMessageAttachments.Add(attachment);
            await _context.SaveChangesAsync();

            return attachment;
        }

        // Supprimer une pièce jointe
        public async Task<bool> DeleteAttachmentAsync(int idMessage, int attachmentId)
        {
            var attachment = await _context.GeneralMessageAttachments
                .FirstOrDefaultAsync(a => a.Id == attachmentId && a.IdMessage == idMessage);

            if (attachment == null)
                throw new MessageException(MessageErrorCode.AttachmentNotFound, $"Pièce jointe {attachmentId} introuvable pour le message {idMessage}.");

            _context.GeneralMessageAttachments.Remove(attachment);
            await _context.SaveChangesAsync();
            return true;
        }

        // Supprimer un message et ses pièces jointes
        public async Task<bool> DeleteMessageAsync(int id)
        {
            var message = await _context.GeneralMessages.FirstOrDefaultAsync(m => m.Id == id);
            if (message == null)
                throw new MessageException(MessageErrorCode.MessageNotFound, $"Message {id} introuvable.");

            var attachments = _context.GeneralMessageAttachments.Where(a => a.IdMessage == id);
            _context.GeneralMessageAttachments.RemoveRange(attachments);

            _context.GeneralMessages.Remove(message);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
