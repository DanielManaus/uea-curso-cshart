using LivrariaOnline.Application.DTOs.Report;

namespace LivrariaOnline.Application.Interfaces.Report;

public interface IGetTopSellingBooks
{
    Task<IReadOnlyList<TopSellingBookResponse>> Execute(int limit);
}
