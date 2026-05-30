using LivrariaOnline.Application.DTOs.Auth;
using LivrariaOnline.Application.DTOs.Author;
using LivrariaOnline.Application.DTOs.Book;
using LivrariaOnline.Application.DTOs.Category;
using LivrariaOnline.Application.DTOs.Order;
using LivrariaOnline.Application.DTOs.Report;
using LivrariaOnline.Domain.Entities;

namespace LivrariaOnline.Application.Mappers;

public static class ResponseMapper
{
    public static MeResponse ToMeResponse(User user)
    {
        return new MeResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }

    public static AuthorResponse ToAuthorResponse(Author author)
    {
        return new AuthorResponse
        {
            Id = author.Id,
            Name = author.Name,
            Biography = author.Biography,
            CreatedAt = author.CreatedAt
        };
    }

    public static CategoryResponse ToCategoryResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt
        };
    }

    public static BookResponse ToBookResponse(Book book, Author author, Category category)
    {
        return new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            Description = book.Description,
            Price = book.Price,
            StockQuantity = book.StockQuantity,
            AuthorId = book.AuthorId,
            AuthorName = author.Name,
            CategoryId = book.CategoryId,
            CategoryName = category.Name,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }

    public static OrderResponse ToOrderResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            UserId = order.UserId,
            Status = order.Status.ToString(),
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                Id = item.Id,
                BookId = item.BookId,
                BookTitle = item.BookTitle,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.TotalPrice
            }).ToList()
        };
    }

    public static TopSellingBookResponse ToTopSellingBookResponse(TopSellingBook report)
    {
        return new TopSellingBookResponse
        {
            BookId = report.BookId,
            Title = report.Title,
            QuantitySold = report.QuantitySold,
            Revenue = report.Revenue
        };
    }
}
