using LivrariaOnline.Domain.Entities;

namespace LivrariaOnline.Domain.Interfaces.Repositories;

public interface IBookRepository
{
    Task AddAsync(Book book);
    Task<IReadOnlyList<Book>> GetAllAsync();
    Task<IReadOnlyList<Book>> GetByAuthorIdAsync(int authorId);
    Task<IReadOnlyList<Book>> GetByCategoryIdAsync(int categoryId);
    Task<Book?> GetByIdAsync(int id);
    Task<bool> IsbnExistsAsync(string isbn, int? ignoredBookId = null);
    void Delete(Book book);
}
