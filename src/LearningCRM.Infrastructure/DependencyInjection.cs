#region Infrastructure Dependency Injection
using LearningCRM.Application.Customers.Interfaces;
using LearningCRM.Infrastructure.Persistence;
using LearningCRM.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LearningCRM.Application.CustomerNotes.Interfaces;
using LearningCRM.Application.CustomerFollowUps.Interfaces;
using LearningCRM.Application.Dashboard.Interfaces;
using LearningCRM.Application.Authentication.Interfaces;
using LearningCRM.Infrastructure.Authentication;


namespace LearningCRM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string migrationsAssembly)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "رشته اتصال DefaultConnection تنظیم نشده است.");
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.MigrationsAssembly(migrationsAssembly)));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        #region Customer Note Repository Registration
        services.AddScoped<
        ICustomerNoteRepository,
        CustomerNoteRepository>();
        #endregion

        #region Customer Follow Up Repository Registration
        services.AddScoped<
        ICustomerFollowUpRepository,
        CustomerFollowUpRepository>();
        #endregion

        #region Dashboard Repository Registration
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        #endregion

        #region Authentication Service Registration
        services.AddScoped<IAuthService, IdentityAuthService>();
    
        services.AddScoped<
        IPasswordRecoveryService,
        IdentityPasswordRecoveryService>();
        #endregion

        return services;
    }
}
#endregion
