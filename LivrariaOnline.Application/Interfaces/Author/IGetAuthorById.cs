using LivrariaOnline.Application.DTOs.Author;

namespace LivrariaOnline.Application.Interfaces.Author;

public interface IGetAuthorById
{
    Task<AuthorResponse> Execute(int id);
}
