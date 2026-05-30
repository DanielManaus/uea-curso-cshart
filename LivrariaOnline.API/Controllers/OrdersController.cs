using LivrariaOnline.API.Extensions;
using LivrariaOnline.Application.DTOs.Order;
using LivrariaOnline.Application.Interfaces.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrariaOnline.API.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromServices] ICreateOrder service,
        [FromBody] CreateOrderRequest request)
    {
        var response = await service.Execute(User.GetUserId(), request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("mine")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine([FromServices] IGetMyOrders service)
    {
        return Ok(await service.Execute(User.GetUserId()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetOrderById service,
        [FromRoute] int id)
    {
        return Ok(await service.Execute(User.GetUserId(), id));
    }
}
