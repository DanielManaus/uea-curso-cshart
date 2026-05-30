using LivrariaOnline.Application.DTOs.Category;
using LivrariaOnline.Application.Interfaces.Category;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Category;

public class GetCategoryByIdService(ICategoryRepository categoryRepository) : IGetCategoryById
{
    public async Task<CategoryResponse> Execute(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Categoria nao encontrada.");

        return ResponseMapper.ToCategoryResponse(category);
    }
}
