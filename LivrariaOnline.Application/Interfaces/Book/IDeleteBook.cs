namespace LivrariaOnline.Application.Interfaces.Book;

public interface IDeleteBook
{
    Task Execute(int id);
}
