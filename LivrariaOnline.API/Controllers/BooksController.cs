using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrariaOnline.API.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromServices] ICreateBook service,
        [FromBody] CreateBookRequest request)
    {
        var response = await service.Execute(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<BookResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromServices] IGetAllBooks getAllBooks,
        [FromServices] IGetBooksByAuthor getBooksByAuthor,
        [FromServices] IGetBooksByCategory getBooksByCategory,
        [FromQuery] int? authorId,
        [FromQuery] int? categoryId)
    {
        if (authorId.HasValue)
        {
            return Ok(await getBooksByAuthor.Execute(authorId.Value));
        }

        if (categoryId.HasValue)
        {
            return Ok(await getBooksByCategory.Execute(categoryId.Value));
        }

        return Ok(await getAllBooks.Execute());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetBookById service,
        [FromRoute] int id)
    {
        return Ok(await service.Execute(id));
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(BookResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(
        [FromServices] IUpdateBook service,
        [FromRoute] int id,
        [FromBody] UpdateBookRequest request)
    {
        return Ok(await service.Execute(id, request));
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(
        [FromServices] IDeleteBook service,
        [FromRoute] int id)
    {
        await service.Execute(id);
        return NoContent();
    }
}
