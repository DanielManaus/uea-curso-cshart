using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;
using DomainBook = LivrariaOnline.Domain.Entities.Book;

namespace LivrariaOnline.Application.Services.Book;

internal class BookResponseBuilder(
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository)
{
    public async Task<BookResponse> Build(DomainBook book)
    {
        var author = await authorRepository.GetByIdAsync(book.AuthorId)
            ?? throw new NotFoundException("Autor do livro nao encontrado.");

        var category = await categoryRepository.GetByIdAsync(book.CategoryId)
            ?? throw new NotFoundException("Categoria do livro nao encontrada.");

        return ResponseMapper.ToBookResponse(book, author, category);
    }

    public async Task<IReadOnlyList<BookResponse>> BuildMany(IReadOnlyList<DomainBook> books)
    {
        var responses = new List<BookResponse>();

        foreach (var book in books)
        {
            responses.Add(await Build(book));
        }

        return responses;
    }
}
