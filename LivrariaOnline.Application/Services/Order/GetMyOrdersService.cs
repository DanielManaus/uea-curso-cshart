using LivrariaOnline.Application.DTOs.Order;
using LivrariaOnline.Application.Interfaces.Order;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;

namespace LivrariaOnline.Application.Services.Order;

public class GetMyOrdersService(IOrderRepository orderRepository) : IGetMyOrders
{
    public async Task<IReadOnlyList<OrderResponse>> Execute(int userId)
    {
        var orders = await orderRepository.GetByUserIdAsync(userId);
        return orders.Select(ResponseMapper.ToOrderResponse).ToList();
    }
}
