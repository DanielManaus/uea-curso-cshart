using LivrariaOnline.Application.DTOs.Category;

namespace LivrariaOnline.Application.Interfaces.Category;

public interface IGetAllCategories
{
    Task<IReadOnlyList<CategoryResponse>> Execute();
}
