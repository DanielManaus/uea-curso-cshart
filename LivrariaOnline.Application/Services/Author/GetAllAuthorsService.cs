using LivrariaOnline.Application.DTOs.Author;
using LivrariaOnline.Application.Interfaces.Author;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;

namespace LivrariaOnline.Application.Services.Author;

public class GetAllAuthorsService(IAuthorRepository authorRepository) : IGetAllAuthors
{
    public async Task<IReadOnlyList<AuthorResponse>> Execute()
    {
        var authors = await authorRepository.GetAllAsync();
        return authors.Select(ResponseMapper.ToAuthorResponse).ToList();
    }
}
