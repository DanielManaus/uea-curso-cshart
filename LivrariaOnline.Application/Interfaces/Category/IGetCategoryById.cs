using LivrariaOnline.Application.DTOs.Category;

namespace LivrariaOnline.Application.Interfaces.Category;

public interface IGetCategoryById
{
    Task<CategoryResponse> Execute(int id);
}
