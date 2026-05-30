using LivrariaOnline.Application.DTOs.Book;

namespace LivrariaOnline.Application.Interfaces.Book;

public interface IGetAllBooks
{
    Task<IReadOnlyList<BookResponse>> Execute();
}
