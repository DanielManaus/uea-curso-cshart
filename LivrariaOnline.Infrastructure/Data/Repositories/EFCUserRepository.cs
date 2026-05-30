using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LivrariaOnline.Infrastructure.Data.Repositories;

public class EFCUserRepository(LivrariaDbContext dbContext) : IUserRepository
{
    public async Task AddAsync(User user)
    {
        await dbContext.Users.AddAsync(user);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await dbContext.Users.FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await dbContext.Users.FirstOrDefaultAsync(user => user.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await dbContext.Users.AnyAsync(user => user.Email == email);
    }
}
