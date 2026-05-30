using LivrariaOnline.Application.DTOs.Book;

namespace LivrariaOnline.Application.Interfaces.Book;

public interface IGetBooksByCategory
{
    Task<IReadOnlyList<BookResponse>> Execute(int categoryId);
}
