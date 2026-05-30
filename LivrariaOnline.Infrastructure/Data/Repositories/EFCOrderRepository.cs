using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LivrariaOnline.Infrastructure.Data.Repositories;

public class EFCOrderRepository(LivrariaDbContext dbContext) : IOrderRepository
{
    public async Task AddAsync(Order order)
    {
        await dbContext.Orders.AddAsync(order);
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await dbContext.Orders.Include(order => order.Items).FirstOrDefaultAsync(order => order.Id == id);
    }

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(int userId)
    {
        return await dbContext.Orders.AsNoTracking()
            .Include(order => order.Items)
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();
    }
}
