using Microsoft.AspNetCore.SignalR;
using SmartMedIA.Application.Metier.Chat.DTOs;

namespace SmartMedIA.Infra.Services.Chat
{
    public class NotificationService
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public NotificationService(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyMessageReceivedAsync(int idMedecinDest, ChatMessageDto message)
        {
            await _hubContext.Clients.User(idMedecinDest.ToString())
                             .SendAsync("ReceiveMessage", message);
        }

        public async Task NotifyMessageReadAsync(int idMedecinSource, long idMessage)
        {
            await _hubContext.Clients.User(idMedecinSource.ToString())
                             .SendAsync("MessageRead", idMessage);
        }
    }
}
