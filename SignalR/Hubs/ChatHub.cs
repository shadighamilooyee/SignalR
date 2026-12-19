using Microsoft.AspNetCore.SignalR;
using SignalR.Services;

namespace SignalR.Hubs;

public class ChatHub : Hub<IChatClient>
{
    private const int MaxGroupLength = 50;

    private readonly IChatService _chat;

    public ChatHub(IChatService chat)
    {
        _chat = chat;
    }

    public Task JoinGroup(string group)
    {
        return Groups.AddToGroupAsync(Context.ConnectionId, ValidateGroup(group));
    }

    public Task LeaveGroup(string group)
    {
        return Groups.RemoveFromGroupAsync(Context.ConnectionId, ValidateGroup(group));
    }

    public Task SendMessage(string group, string user, string text)
    {
        return _chat.SendMessageAsync(group, user, text);
    }

    private static string ValidateGroup(string group)
    {
        if (string.IsNullOrWhiteSpace(group))
        {
            throw new HubException("Group is required.");
        }

        var trimmed = group.Trim();
        if (trimmed.Length > MaxGroupLength)
        {
            throw new HubException($"Group must be at most {MaxGroupLength} characters.");
        }

        return trimmed;
    }
}
