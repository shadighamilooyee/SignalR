using Microsoft.AspNetCore.SignalR;
using SignalR.Hubs;
using SignalR.Models;

namespace SignalR.Services;
public class ChatService : IChatService
{
    private const int MaxMessages = 100;

    private readonly IHubContext<ChatHub, IChatClient> _hub;
    private readonly List<ChatMessage> _messages = [];
    private readonly object _lock = new();

    public ChatService(IHubContext<ChatHub, IChatClient> hub)
    {
        _hub = hub;
    }

    public IReadOnlyList<ChatMessage> GetMessages()
    {
        lock (_lock)
        {
            return _messages.ToArray();
        }
    }

    public async Task<ChatMessage> SendMessageAsync(
        string user, string text, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user) || user.Length > 30)
        {
            throw new ArgumentException("User is required and must be at most 30 characters.", nameof(user));
        }

        if (string.IsNullOrWhiteSpace(text) || text.Length > 500)
        {
            throw new ArgumentException("Text is required and must be at most 500 characters.", nameof(text));
        }

        var message = new ChatMessage(user.Trim(), text.Trim(), DateTimeOffset.UtcNow);

        lock (_lock)
        {
            _messages.Add(message);
            if (_messages.Count > MaxMessages)
            {
                _messages.RemoveAt(0);
            }
        }
        await _hub.Clients.All.ReceiveMessage(message);

        return message;
    }
}
