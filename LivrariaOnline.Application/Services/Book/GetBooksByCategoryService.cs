using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Book;

public class GetBooksByCategoryService(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository) : IGetBooksByCategory
{
    public async Task<IReadOnlyList<BookResponse>> Execute(int categoryId)
    {
        if (await categoryRepository.GetByIdAsync(categoryId) is null)
        {
            throw new NotFoundException("Categoria nao encontrada.");
        }

        var books = await bookRepository.GetByCategoryIdAsync(categoryId);
        return await new BookResponseBuilder(authorRepository, categoryRepository).BuildMany(books);
    }
}
