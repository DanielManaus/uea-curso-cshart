using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LivrariaOnline.Infrastructure.Data.Repositories;

public class EFCCategoryRepository(LivrariaDbContext dbContext) : ICategoryRepository
{
    public async Task AddAsync(Category category)
    {
        await dbContext.Categories.AddAsync(category);
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await dbContext.Categories.AsNoTracking().OrderBy(category => category.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id);
    }

    public async Task<bool> NameExistsAsync(string name)
    {
        return await dbContext.Categories.AnyAsync(category => category.Name.ToLower() == name.ToLower());
    }
}
