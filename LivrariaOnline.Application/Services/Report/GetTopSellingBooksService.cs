using LivrariaOnline.Application.DTOs.Report;
using LivrariaOnline.Application.Interfaces.Report;
using LivrariaOnline.Application.Mappers;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Exceptions.Exceptions;

namespace LivrariaOnline.Application.Services.Report;

public class GetTopSellingBooksService(IReportRepository reportRepository) : IGetTopSellingBooks
{
    public async Task<IReadOnlyList<TopSellingBookResponse>> Execute(int limit)
    {
        if (limit <= 0 || limit > 50)
        {
            throw new AppValidationException("O limite deve ficar entre 1 e 50.");
        }

        var result = await reportRepository.GetTopSellingBooksAsync(limit);
        return result.Select(ResponseMapper.ToTopSellingBookResponse).ToList();
    }
}
