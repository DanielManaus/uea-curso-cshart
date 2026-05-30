using LivrariaOnline.Domain.Interfaces;

namespace LivrariaOnline.Infrastructure.Data;

public class EFCUnitOfWork(LivrariaDbContext dbContext) : IUnitOfWork
{
    public async Task CommitAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}
