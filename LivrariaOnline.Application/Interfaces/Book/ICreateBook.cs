using LivrariaOnline.Application.DTOs.Book;

namespace LivrariaOnline.Application.Interfaces.Book;

public interface ICreateBook
{
    Task<BookResponse> Execute(CreateBookRequest request);
}
