using LivrariaOnline.Application.DTOs.Author;

namespace LivrariaOnline.Application.Interfaces.Author;

public interface ICreateAuthor
{
    Task<AuthorResponse> Execute(CreateAuthorRequest request);
}
