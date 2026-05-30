using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LivrariaOnline.Infrastructure.Data.Repositories;

public class EFCBookRepository(LivrariaDbContext dbContext) : IBookRepository
{
    public async Task AddAsync(Book book)
    {
        await dbContext.Books.AddAsync(book);
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync()
    {
        return await dbContext.Books.AsNoTracking().OrderBy(book => book.Title).ToListAsync();
    }

    public async Task<IReadOnlyList<Book>> GetByAuthorIdAsync(int authorId)
    {
        return await dbContext.Books.AsNoTracking()
            .Where(book => book.AuthorId == authorId)
            .OrderBy(book => book.Title)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Book>> GetByCategoryIdAsync(int categoryId)
    {
        return await dbContext.Books.AsNoTracking()
            .Where(book => book.CategoryId == categoryId)
            .OrderBy(book => book.Title)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await dbContext.Books.FirstOrDefaultAsync(book => book.Id == id);
    }

    public async Task<bool> IsbnExistsAsync(string isbn, int? ignoredBookId = null)
    {
        return await dbContext.Books.AnyAsync(book => book.Isbn == isbn && (!ignoredBookId.HasValue || book.Id != ignoredBookId));
    }

    public void Delete(Book book)
    {
        dbContext.Books.Remove(book);
    }
}
