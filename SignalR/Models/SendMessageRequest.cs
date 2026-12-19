using System.ComponentModel.DataAnnotations;

namespace SignalR.Models;

// Request body for POST /api/messages. [ApiController] validates these
// attributes automatically and returns 400 if they fail.
public record SendMessageRequest(
    [Required, MaxLength(30)] string User,
    [Required, MaxLength(500)] string Text);
