using LivrariaOnline.Domain.Entities;

namespace LivrariaOnline.Domain.Interfaces.Repositories;

public interface IAuthorRepository
{
    Task AddAsync(Author author);
    Task<IReadOnlyList<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name);
}
