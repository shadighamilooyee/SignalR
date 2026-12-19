namespace SignalR.Models;
public record ChatMessage(string Group, string User, string Text, DateTimeOffset SentAt);
