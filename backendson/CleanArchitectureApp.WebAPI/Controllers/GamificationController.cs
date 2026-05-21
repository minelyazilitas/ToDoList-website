using System.Security.Claims; // kimlik dogrulama islemleri için
using System.Threading.Tasks; // asenkron programlama icin 
using CleanArchitectureApp.Application.Features.Gamification.Queries.GetUserBadges; // rozet sorgulari
using MediatR; // CQRS pattern'i kullanmak icin
using Microsoft.AspNetCore.Authorization; // yetkilendirme icin
using Microsoft.AspNetCore.Mvc; // MVC pattern'i kullanmak icin

namespace CleanArchitectureApp.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GamificationController : ControllerBase
{
    private readonly IMediator _mediator;

    public GamificationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("my-badges")]
    public async Task<IActionResult> GetMyBadges()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out int userId))
        {
            return Unauthorized(new { Success = false, Message = "Kullanıcı kimliği alınamadı." });
        }

        var query = new GetUserBadgesQuery { UserId = userId };
        var response = await _mediator.Send(query);

        return Ok(response);
    }
}
