using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Book;

public class DeleteBookService(IBookRepository bookRepository, IUnitOfWork unitOfWork) : IDeleteBook
{
    public async Task Execute(int id)
    {
        var book = await bookRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Livro nao encontrado.");

        bookRepository.Delete(book);
        await unitOfWork.CommitAsync();
    }
}
