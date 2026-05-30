using LivrariaOnline.Application.Interfaces.Auth;
using LivrariaOnline.Application.Interfaces.Author;
using LivrariaOnline.Application.Interfaces.Book;
using LivrariaOnline.Application.Interfaces.Category;
using LivrariaOnline.Application.Interfaces.Order;
using LivrariaOnline.Application.Interfaces.Report;
using LivrariaOnline.Application.Security;
using LivrariaOnline.Application.Services.Auth;
using LivrariaOnline.Application.Services.Author;
using LivrariaOnline.Application.Services.Book;
using LivrariaOnline.Application.Services.Category;
using LivrariaOnline.Application.Services.Order;
using LivrariaOnline.Application.Services.Report;
using Microsoft.Extensions.DependencyInjection;

namespace LivrariaOnline.Application;

public static class ApplicationDependencyInjectionExtension
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();

        services.AddScoped<IRegisterUser, RegisterUserService>();
        services.AddScoped<ILoginUser, LoginUserService>();
        services.AddScoped<IGetCurrentUser, GetCurrentUserService>();

        services.AddScoped<ICreateAuthor, CreateAuthorService>();
        services.AddScoped<IGetAllAuthors, GetAllAuthorsService>();
        services.AddScoped<IGetAuthorById, GetAuthorByIdService>();

        services.AddScoped<ICreateCategory, CreateCategoryService>();
        services.AddScoped<IGetAllCategories, GetAllCategoriesService>();
        services.AddScoped<IGetCategoryById, GetCategoryByIdService>();

        services.AddScoped<ICreateBook, CreateBookService>();
        services.AddScoped<IGetAllBooks, GetAllBooksService>();
        services.AddScoped<IGetBookById, GetBookByIdService>();
        services.AddScoped<IGetBooksByAuthor, GetBooksByAuthorService>();
        services.AddScoped<IGetBooksByCategory, GetBooksByCategoryService>();
        services.AddScoped<IUpdateBook, UpdateBookService>();
        services.AddScoped<IDeleteBook, DeleteBookService>();

        services.AddScoped<ICreateOrder, CreateOrderService>();
        services.AddScoped<IGetMyOrders, GetMyOrdersService>();
        services.AddScoped<IGetOrderById, GetOrderByIdService>();

        services.AddScoped<IGetTopSellingBooks, GetTopSellingBooksService>();

        return services;
    }
}
