using SmartMed.Domain.Entities.DataMetier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.Interfaces
{
    public interface IMessageService
    {
        Task<GeneralMessage> SendMessageAsync(GeneralMessage message, IEnumerable<GeneralMessageAttachment>? attachments = null);
        Task<GeneralMessage?> GetMessageByIdAsync(int id);
        Task<IEnumerable<GeneralMessage>> GetInboxAsync(int idDestinataire, string? statut = null, string? priorite = null);
        Task<IEnumerable<GeneralMessage>> GetSentAsync(int idExpediteur);
        Task<bool> MarkAsReadAsync(int id);
        Task<GeneralMessageAttachment> AddAttachmentAsync(int idMessage, GeneralMessageAttachment attachment);
        Task<bool> DeleteAttachmentAsync(int idMessage, int attachmentId);
        Task<bool> DeleteMessageAsync(int id);
    }

}
