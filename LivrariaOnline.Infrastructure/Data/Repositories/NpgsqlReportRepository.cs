using LivrariaOnline.Domain.Entities;
using LivrariaOnline.Domain.Interfaces.Repositories;
using Npgsql;

namespace LivrariaOnline.Infrastructure.Data.Repositories;

public class NpgsqlReportRepository(string connectionString) : IReportRepository
{
    public async Task<IReadOnlyList<TopSellingBook>> GetTopSellingBooksAsync(int limit)
    {
        const string sql = """
            SELECT
                b.id AS book_id,
                b.title,
                COALESCE(SUM(oi.quantity), 0)::int AS quantity_sold,
                COALESCE(SUM(oi.quantity * oi.unit_price), 0)::numeric AS revenue
            FROM books b
            INNER JOIN order_items oi ON oi.book_id = b.id
            GROUP BY b.id, b.title
            ORDER BY quantity_sold DESC, revenue DESC, b.title ASC
            LIMIT @limit;
            """;

        var books = new List<TopSellingBook>();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@limit", limit);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            books.Add(new TopSellingBook
            {
                BookId = reader.GetInt32(0),
                Title = reader.GetString(1),
                QuantitySold = reader.GetInt32(2),
                Revenue = reader.GetDecimal(3)
            });
        }

        return books;
    }
}
