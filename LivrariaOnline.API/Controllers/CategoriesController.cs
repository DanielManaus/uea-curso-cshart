using LivrariaOnline.Application.DTOs.Category;
using LivrariaOnline.Application.Interfaces.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrariaOnline.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromServices] ICreateCategory service,
        [FromBody] CreateCategoryRequest request)
    {
        var response = await service.Execute(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllCategories service)
    {
        return Ok(await service.Execute());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetCategoryById service,
        [FromRoute] int id)
    {
        return Ok(await service.Execute(id));
    }
}
