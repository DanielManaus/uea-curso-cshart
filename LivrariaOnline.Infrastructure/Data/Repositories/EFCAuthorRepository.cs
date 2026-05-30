using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LivrariaOnline.Infrastructure.Data.Repositories;

public class EFCAuthorRepository(LivrariaDbContext dbContext) : IAuthorRepository
{
    public async Task AddAsync(Author author)
    {
        await dbContext.Authors.AddAsync(author);
    }

    public async Task<IReadOnlyList<Author>> GetAllAsync()
    {
        return await dbContext.Authors.AsNoTracking().OrderBy(author => author.Name).ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await dbContext.Authors.FirstOrDefaultAsync(author => author.Id == id);
    }

    public async Task<bool> NameExistsAsync(string name)
    {
        return await dbContext.Authors.AnyAsync(author => author.Name.ToLower() == name.ToLower());
    }
}
