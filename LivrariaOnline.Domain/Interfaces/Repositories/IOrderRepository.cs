using LivrariaOnline.Domain.Entities;

namespace LivrariaOnline.Domain.Interfaces.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(int id);
    Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId);
}
