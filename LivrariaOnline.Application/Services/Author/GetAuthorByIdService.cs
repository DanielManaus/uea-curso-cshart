using LivrariaOnline.Application.DTOs.Author;
using LivrariaOnline.Application.Interfaces.Author;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Author;

public class GetAuthorByIdService(IAuthorRepository authorRepository) : IGetAuthorById
{
    public async Task<AuthorResponse> Execute(int id)
    {
        var author = await authorRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Autor nao encontrado.");

        return ResponseMapper.ToAuthorResponse(author);
    }
}
