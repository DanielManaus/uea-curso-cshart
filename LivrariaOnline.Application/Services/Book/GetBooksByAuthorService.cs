using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Book;

public class GetBooksByAuthorService(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository) : IGetBooksByAuthor
{
    public async Task<IReadOnlyList<BookResponse>> Execute(int authorId)
    {
        if (await authorRepository.GetByIdAsync(authorId) is null)
        {
            throw new NotFoundException("Autor nao encontrado.");
        }

        var books = await bookRepository.GetByAuthorIdAsync(authorId);
        return await new BookResponseBuilder(authorRepository, categoryRepository).BuildMany(books);
    }
}
