using LivrariaOnline.Application.DTOs.Report;
using LivrariaOnline.Application.Interfaces.Report;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrariaOnline.API.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    [HttpGet("top-selling-books")]
    [ProducesResponseType(typeof(IReadOnlyList<TopSellingBookResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopSellingBooks(
        [FromServices] IGetTopSellingBooks service,
        [FromQuery] int limit = 5)
    {
        return Ok(await service.Execute(limit));
    }
}
