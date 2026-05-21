using System;
using System.Security.Claims; // kimlik dogrulama islemleri için
using System.Threading.Tasks; // asenkron programlama icin 
using CleanArchitectureApp.Application.Features.Habits.Commands.AddHabitProgress; // aliskanlik sorgulari
using CleanArchitectureApp.Application.Features.Habits.Commands.RemoveHabitProgress; // aliskanlik sorgulari
using CleanArchitectureApp.Application.Features.Habits.Queries.GetHabitTrackingHistory; // aliskanlik sorgulari
using MediatR; // CQRS pattern'i kullanmak icin
using Microsoft.AspNetCore.Authorization; // yetkilendirme icin
using Microsoft.AspNetCore.Mvc; // MVC pattern'i kullanmak icin

namespace CleanArchitectureApp.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class HabitTrackingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public HabitTrackingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> AddHabitProgress([FromBody] AddHabitProgressCommand command)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userIdString, out int userId))
        {
            command.UserId = userId;
        }

        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHabitTrackingHistory([FromQuery] int habitId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int userId = int.TryParse(userIdString, out int parsedId) ? parsedId : 0;

        var query = new GetHabitTrackingHistoryQuery
        {
            HabitId = habitId,
            UserId = userId,
            StartDate = startDate,
            EndDate = endDate
        };

        var response = await _mediator.Send(query);
        return Ok(response);
    }

    [HttpDelete("undo/{habitId}")]
    public async Task<IActionResult> UndoHabitProgress(int habitId)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int userId = int.TryParse(userIdString, out int parsedId) ? parsedId : 0;

        var command = new RemoveHabitProgressCommand
        {
            HabitId = habitId,
            UserId = userId
        };

        var response = await _mediator.Send(command);
        return Ok(response);
    }
}
