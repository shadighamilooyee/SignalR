using Microsoft.AspNetCore.Mvc;
using SignalR.Models;
using SignalR.Services;

namespace SignalR.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private readonly IChatService _chat;

    public MessagesController(IChatService chat)
    {
        _chat = chat;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<ChatMessage>> GetMessages([FromQuery] string? group)
    {
        if (string.IsNullOrWhiteSpace(group))
        {
            return ValidationProblem("A 'group' query parameter is required.");
        }

        return Ok(_chat.GetMessages(group.Trim()));
    }

    [HttpPost]
    public async Task<ActionResult<ChatMessage>> SendMessage(
        SendMessageRequest request, CancellationToken cancellationToken)
    {
        var message = await _chat.SendMessageAsync(
            request.Group, request.User, request.Text, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, message);
    }
}
