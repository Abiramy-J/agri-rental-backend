using AgriRental.Application.IContext;
using AgriRental.Application.Interfaces.IRepositories;
using AgriRental.Infrastructure.Context;
using AgriRental.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgriRental.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register DbContext
        services.AddDbContext<AgriRentalDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AgriRentalDbContext).Assembly.FullName)));

        services.AddScoped<IAgriRentalDbContext>(provider => provider.GetRequiredService<AgriRentalDbContext>());

        // Register Repositories
        services.AddScoped<IUserRepository, EFUserRepository>();
        services.AddScoped<IMachineRepository, EFMachineRepository>();
        services.AddScoped<IBookingRepository, EFBookingRepository>();
        services.AddScoped<IWorkerRepository, EFWorkerRepository>();
        services.AddScoped<IReviewRepository, EFReviewRepository>();
        services.AddScoped<IPaymentRepository, EFPaymentRepository>();
        services.AddScoped<IWalletRepository, EFWalletRepository>();

        return services;
    }
}
