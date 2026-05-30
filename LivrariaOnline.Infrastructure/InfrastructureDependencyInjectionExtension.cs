using LivrariaOnline.Domain.Interfaces;
using LivrariaOnline.Domain.Interfaces.Repositories;
using LivrariaOnline.Infrastructure.Data;
using LivrariaOnline.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LivrariaOnline.Infrastructure;

public static class InfrastructureDependencyInjectionExtension
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' nao configurada.");

        services.AddDbContext<LivrariaDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, EFCUserRepository>();
        services.AddScoped<IAuthorRepository, EFCAuthorRepository>();
        services.AddScoped<ICategoryRepository, EFCCategoryRepository>();
        services.AddScoped<IBookRepository, EFCBookRepository>();
        services.AddScoped<IOrderRepository, EFCOrderRepository>();
        services.AddScoped<IReportRepository>(_ => new NpgsqlReportRepository(connectionString));
        services.AddScoped<IUnitOfWork, EFCUnitOfWork>();

        return services;
    }
}
