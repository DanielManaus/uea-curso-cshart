using LivrariaOnline.Application.DTOs.Order;

namespace LivrariaOnline.Application.Interfaces.Order;

public interface IGetMyOrders
{
    Task<IReadOnlyList<OrderResponse>> Execute(int userId);
}
