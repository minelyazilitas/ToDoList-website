using System.Threading.Tasks; // asenkron programlama icin 
using CleanArchitectureApp.Application.Features.Categories.Queries.GetCategories; // kategori sorgulari
using MediatR; // CQRS pattern'i kullanmak icin
using Microsoft.AspNetCore.Authorization; // yetkilendirme icin
using Microsoft.AspNetCore.Mvc; // MVC pattern'i kullanmak icin

namespace CleanArchitectureApp.WebAPI.Controllers;

[Authorize] // yetkili kullanicilarin erismesine izin verir
[ApiController] // Api controller oldugunu belirtir 
[Route("api/[controller]")] // api/[controller] seklinde route'u belirtir
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var response = await _mediator.Send(new GetCategoriesQuery());
        return Ok(response);
    }
}
