using Microsoft.AspNetCore.SignalR;
using MediatR;
using SmartMedIA.Application.Metier.Chat.DTOs;
using SmartMed.Application.Metier.Chat.Commands;

public class ChatHub : Hub
{
    private readonly IMediator _mediator;

    public ChatHub(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Envoi d’un message : insertion en base via MediatR + diffusion temps réel
    /// </summary>
    public async Task SendMessage(SendMessageDto dto)
    {
        // 1️⃣ Persister en base via MediatR (EF Core / SQL)
        var idMessage = await _mediator.Send(new SendMessageCommand(dto));

        // 2️⃣ Construire le payload pour diffusion
        var payload = new
        {
            dto.IdConversation,
            dto.IdMedecinSource,
            dto.IdMedecinDest,
            dto.Message,
            dto.TraceId,
            idMessage,
            dateEnvoi = DateTime.Now
        };

        // 3️⃣ Diffuser à tous les clients connectés
        await Clients.All.SendAsync("ReceiveMessage", payload);
    }
}
