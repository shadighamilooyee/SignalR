using System.ComponentModel.DataAnnotations;

namespace SignalR.Models;
public record SendMessageRequest(
    [Required, MaxLength(50)] string Group,
    [Required, MaxLength(30)] string User,
    [Required, MaxLength(500)] string Text);
