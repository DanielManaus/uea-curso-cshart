using LivrariaOnline.Application.DTOs.Category;
using LivrariaOnline.Application.Interfaces.Category;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Category;

public class CreateCategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork) : ICreateCategory
{
    public async Task<CategoryResponse> Execute(CreateCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new AppValidationException("O nome da categoria e obrigatorio.");
        }

        if (await categoryRepository.NameExistsAsync(request.Name.Trim()))
        {
            throw new ConflictException("Ja existe categoria cadastrada com esse nome.");
        }

        var category = new LivrariaOnline.Domain.Entities.Category(request.Name.Trim(), request.Description?.Trim());

        await categoryRepository.AddAsync(category);
        await unitOfWork.CommitAsync();

        return ResponseMapper.ToCategoryResponse(category);
    }
}
