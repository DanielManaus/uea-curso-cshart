using LivrariaOnline.Application.DTOs.Author;
using LivrariaOnline.Application.Interfaces.Author;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Author;

public class CreateAuthorService(IAuthorRepository authorRepository, IUnitOfWork unitOfWork) : ICreateAuthor
{
    public async Task<AuthorResponse> Execute(CreateAuthorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new AppValidationException("O nome do autor e obrigatorio.");
        }

        if (await authorRepository.NameExistsAsync(request.Name.Trim()))
        {
            throw new ConflictException("Ja existe autor cadastrado com esse nome.");
        }

        var author = new LivrariaOnline.Domain.Entities.Author(request.Name.Trim(), request.Biography?.Trim());

        await authorRepository.AddAsync(author);
        await unitOfWork.CommitAsync();

        return ResponseMapper.ToAuthorResponse(author);
    }
}
