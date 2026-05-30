using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Book;

public class GetBookByIdService(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository) : IGetBookById
{
    public async Task<BookResponse> Execute(int id)
    {
        var book = await bookRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Livro nao encontrado.");

        return await new BookResponseBuilder(authorRepository, categoryRepository).Build(book);
    }
}
