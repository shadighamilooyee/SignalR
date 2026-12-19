using Microsoft.AspNetCore.SignalR;
using SignalR.Hubs;
using SignalR.Models;

namespace SignalR.Services;
public class ChatService : IChatService
{
    private const int MaxMessagesPerGroup = 100;
    private const int MaxGroupLength = 50;

    private readonly IHubContext<ChatHub, IChatClient> _hub;
    private readonly Dictionary<string, List<ChatMessage>> _messagesByGroup = new(StringComparer.Ordinal);
    private readonly object _lock = new();

    public ChatService(IHubContext<ChatHub, IChatClient> hub)
    {
        _hub = hub;
    }

    public IReadOnlyList<ChatMessage> GetMessages(string group)
    {
        lock (_lock)
        {
            return _messagesByGroup.TryGetValue(group, out var messages)
                ? messages.ToArray()
                : [];
        }
    }

    public async Task<ChatMessage> SendMessageAsync(
        string group, string user, string text, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(group) || group.Length > MaxGroupLength)
        {
            throw new ArgumentException(
                $"Group is required and must be at most {MaxGroupLength} characters.", nameof(group));
        }

        if (string.IsNullOrWhiteSpace(user) || user.Length > 30)
        {
            throw new ArgumentException("User is required and must be at most 30 characters.", nameof(user));
        }

        if (string.IsNullOrWhiteSpace(text) || text.Length > 500)
        {
            throw new ArgumentException("Text is required and must be at most 500 characters.", nameof(text));
        }

        var groupName = group.Trim();
        var message = new ChatMessage(groupName, user.Trim(), text.Trim(), DateTimeOffset.UtcNow);

        lock (_lock)
        {
            if (!_messagesByGroup.TryGetValue(groupName, out var messages))
            {
                messages = [];
                _messagesByGroup[groupName] = messages;
            }

            messages.Add(message);
            if (messages.Count > MaxMessagesPerGroup)
            {
                messages.RemoveAt(0);
            }
        }
        await _hub.Clients.Group(groupName).ReceiveMessage(message);

        return message;
    }
}
