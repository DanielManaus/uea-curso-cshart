using LivrariaOnline.Application.DTOs.Category;
using LivrariaOnline.Application.Interfaces.Category;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;

namespace LivrariaOnline.Application.Services.Category;

public class GetAllCategoriesService(ICategoryRepository categoryRepository) : IGetAllCategories
{
    public async Task<IReadOnlyList<CategoryResponse>> Execute()
    {
        var categories = await categoryRepository.GetAllAsync();
        return categories.Select(ResponseMapper.ToCategoryResponse).ToList();
    }
}
