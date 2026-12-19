using Microsoft.AspNetCore.SignalR;
using SignalR.Services;

namespace SignalR.Hubs;

public class ChatHub : Hub<IChatClient>
{
    private readonly IChatService _chat;

    public ChatHub(IChatService chat)
    {
        _chat = chat;
    }
    public Task SendMessage(string user, string text)
    {
        return _chat.SendMessageAsync(user, text);
    }
}
