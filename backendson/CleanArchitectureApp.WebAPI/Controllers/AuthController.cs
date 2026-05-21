using Microsoft.AspNetCore.Mvc; // MVC pattern'i kullanmak icin
using MediatR; // CQRS pattern'i kullanmak icin
using CleanArchitectureApp.Application.Features.Auth.Register; // kayit islemleri icin
using CleanArchitectureApp.Application.Features.Auth.Login; // giris islemleri icin

namespace CleanArchitectureApp.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Hata: " + ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}