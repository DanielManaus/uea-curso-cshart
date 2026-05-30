using LivrariaOnline.Application.DTOs.Book;

namespace LivrariaOnline.Application.Interfaces.Book;

public interface IGetBookById
{
    Task<BookResponse> Execute(int id);
}
