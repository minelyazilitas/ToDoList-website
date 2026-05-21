using System.Security.Claims; // kimlik dogrulama islemleri için
using System.Threading.Tasks; // asenkron programlama icin 
using CleanArchitectureApp.Application.Features.Notifications.Commands.MarkNotificationAsRead; // bildirim sorgulari
using CleanArchitectureApp.Application.Features.Notifications.Queries.GetUnreadNotifications; // bildirim sorgulari
using MediatR; // CQRS pattern'i kullanmak icin
using Microsoft.AspNetCore.Authorization; // yetkilendirme icin
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureApp.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("unread")]
    public async Task<IActionResult> GetUnreadNotifications()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int userId))
        {
            return Unauthorized(new { Success = false, Message = "Kullanıcı kimliği alınamadı." });
        }

        var query = new GetUnreadNotificationsQuery { UserId = userId };
        var response = await _mediator.Send(query);

        return Ok(response);
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int userId))
        {
            return Unauthorized(new { Success = false, Message = "Kullanıcı kimliği alınamadı." });
        }

        var command = new MarkNotificationAsReadCommand { Id = id, UserId = userId };
        var response = await _mediator.Send(command);

        return Ok(response);
    }
}
