using LivrariaOnline.Application.DTOs.Author;
using LivrariaOnline.Application.Interfaces.Author;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrariaOnline.API.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(AuthorResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromServices] ICreateAuthor service,
        [FromBody] CreateAuthorRequest request)
    {
        var response = await service.Execute(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<AuthorResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllAuthors service)
    {
        return Ok(await service.Execute());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthorResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetAuthorById service,
        [FromRoute] int id)
    {
        return Ok(await service.Execute(id));
    }
}
