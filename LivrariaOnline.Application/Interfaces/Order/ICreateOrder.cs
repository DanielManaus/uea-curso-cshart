using LivrariaOnline.Application.DTOs.Order;

namespace LivrariaOnline.Application.Interfaces.Order;

public interface ICreateOrder
{
    Task<OrderResponse> Execute(int userId, CreateOrderRequest request);
}
