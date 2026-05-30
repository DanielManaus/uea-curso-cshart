using LivrariaOnline.Application.DTOs.Order;

namespace LivrariaOnline.Application.Interfaces.Order;

public interface IGetOrderById
{
    Task<OrderResponse> Execute(int userId, int orderId);
}
