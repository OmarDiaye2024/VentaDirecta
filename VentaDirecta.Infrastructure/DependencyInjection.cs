using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VentaDirecta.Application.Interfaces;
using VentaDirecta.Infrastructure.Persistence;
using VentaDirecta.Infrastructure.Repositories;

namespace VentaDirecta.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ISellerRepository, SellerRepository>();

        return services;
    }
}

