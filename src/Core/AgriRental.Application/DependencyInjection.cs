using AgriRental.Application.Interfaces.IServices;
using AgriRental.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AgriRental.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // Register FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register Services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IMachineService, MachineService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IWorkerService, WorkerService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IWalletService, WalletService>();

        return services;
    }
}
