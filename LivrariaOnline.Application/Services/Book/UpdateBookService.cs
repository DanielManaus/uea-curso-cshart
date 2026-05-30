using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Book;

public class UpdateBookService(
    IBookRepository bookRepository,
    IAuthorRepository authorRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork) : IUpdateBook
{
    public async Task<BookResponse> Execute(int id, UpdateBookRequest request)
    {
        var book = await bookRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Livro nao encontrado.");

        if (await authorRepository.GetByIdAsync(request.AuthorId) is null)
        {
            throw new AppValidationException("O autor informado nao existe.");
        }

        if (await categoryRepository.GetByIdAsync(request.CategoryId) is null)
        {
            throw new AppValidationException("A categoria informada nao existe.");
        }

        if (await bookRepository.IsbnExistsAsync(request.Isbn.Trim(), id))
        {
            throw new ConflictException("Ja existe outro livro cadastrado com esse ISBN.");
        }

        book.Update(
            request.Title.Trim(),
            request.Isbn.Trim(),
            request.Description?.Trim(),
            request.Price,
            request.StockQuantity,
            request.AuthorId,
            request.CategoryId);

        await unitOfWork.CommitAsync();

        return await new BookResponseBuilder(authorRepository, categoryRepository).Build(book);
    }
}
