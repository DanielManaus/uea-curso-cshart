using LivrariaOnline.Application.DTOs.Order;
using LivrariaOnline.Application.Interfaces.Order;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Order;

public class GetOrderByIdService(IOrderRepository orderRepository) : IGetOrderById
{
    public async Task<OrderResponse> Execute(int userId, int orderId)
    {
        var order = await orderRepository.GetByIdAsync(orderId)
            ?? throw new NotFoundException("Pedido nao encontrado.");

        if (order.UserId != userId)
        {
            throw new UnauthorizedAppException("Voce nao pode acessar esse pedido.");
        }

        return ResponseMapper.ToOrderResponse(order);
    }
}
