using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Book;

public class CreateBookService(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork) : ICreateBook
{
    public async Task<BookResponse> Execute(CreateBookRequest request)
    {
        await ValidateRelationships(request.AuthorId, request.CategoryId);

        if (await bookRepository.IsbnExistsAsync(request.Isbn.Trim()))
        {
            throw new ConflictException("Ja existe livro cadastrado com esse ISBN.");
        }

        var book = new LivrariaOnline.Domain.Entities.Book(
            request.Title.Trim(),
            request.Isbn.Trim(),
            request.Description?.Trim(),
            request.Price,
            request.StockQuantity,
            request.AuthorId,
            request.CategoryId);

        await bookRepository.AddAsync(book);
        await unitOfWork.CommitAsync();

        return await new BookResponseBuilder(authorRepository, categoryRepository).Build(book);
    }

    private async Task ValidateRelationships(int authorId, int categoryId)
    {
        if (await authorRepository.GetByIdAsync(authorId) is null)
        {
            throw new AppValidationException("O autor informado nao existe.");
        }

        if (await categoryRepository.GetByIdAsync(categoryId) is null)
        {
            throw new AppValidationException("A categoria informada nao existe.");
        }
    }
}
