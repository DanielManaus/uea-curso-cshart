using LivrariaOnline.Application.DTOs.Author;

namespace LivrariaOnline.Application.Interfaces.Author;

public interface IGetAllAuthors
{
    Task<IReadOnlyList<AuthorResponse>> Execute();
}
