using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces.Repositories;

namespace LivrariaOnline.Application.Services.Book;

public class GetAllBooksService(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository) : IGetAllBooks
{
    public async Task<IReadOnlyList<BookResponse>> Execute()
    {
        var books = await bookRepository.GetAllAsync();
        return await new BookResponseBuilder(authorRepository, categoryRepository).BuildMany(books);
    }
}
