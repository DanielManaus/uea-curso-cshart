using LivrariaOnline.Application.DTOs.Book;

namespace LivrariaOnline.Application.Interfaces.Book;

public interface IUpdateBook
{
    Task<BookResponse> Execute(int id, UpdateBookRequest request);
}
