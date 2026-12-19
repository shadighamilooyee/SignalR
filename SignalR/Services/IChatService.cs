using SignalR.Models;

namespace SignalR.Services;

public interface IChatService
{
    IReadOnlyList<ChatMessage> GetMessages();
    Task<ChatMessage> SendMessageAsync(string user, string text, CancellationToken cancellationToken = default);
}
