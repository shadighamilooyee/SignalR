namespace SignalR.Models;

// The shape sent to browsers over both SignalR and REST.
public record ChatMessage(string User, string Text, DateTimeOffset SentAt);
