using SignalR.Models;

namespace SignalR.Hubs;
public interface IChatClient
{
    Task ReceiveMessage(ChatMessage message);
}
