using LivrariaOnline.Application.DTOs.Category;

namespace LivrariaOnline.Application.Interfaces.Category;

public interface ICreateCategory
{
    Task<CategoryResponse> Execute(CreateCategoryRequest request);
}
