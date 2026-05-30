using LivrariaOnline.Domain.Entities;

namespace LivrariaOnline.Domain.Interfaces.Repositories;

public interface IReportRepository
{
    Task<IReadOnlyList<TopSellingBook>> GetTopSellingBooksAsync(int limit);
}
