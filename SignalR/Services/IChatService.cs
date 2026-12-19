using SignalR.Models;

namespace SignalR.Services;

public interface IChatService
{
    IReadOnlyList<ChatMessage> GetMessages(string group);
    Task<ChatMessage> SendMessageAsync(
        string group, string user, string text, CancellationToken cancellationToken = default);
}
