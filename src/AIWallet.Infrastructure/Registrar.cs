using AIWallet.Core.Entities;
using AIWallet.Core.Persistence;
using AIWallet.Infrastructure.Data;
using AIWallet.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIWallet.Infrastructure;

public static class Registrar
{
    public static IServiceCollection AddInfrastructureLayer(
        this IServiceCollection services)
    {
        services.AddScoped<IMainRepository, MainRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork<MainDbContext>>();

        return services;
    }

    public static IServiceCollection AddMainDatabase(
        this IServiceCollection services,
        IConfiguration configuration,
        string mainDbConnectionSection = "MainDatabase")
    {
        var connectionString = configuration.GetConnectionString(mainDbConnectionSection);

        services.AddDbContext<MainDbContext>(options =>
        {
            options.UseNpgsql(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(MainDbContext).Assembly.FullName);
            });
        });

        services.AddIdentityCore<User>(options =>
        {
            options.SignIn.RequireConfirmedAccount = true;

            options.Password.RequiredLength = 8;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;

            options.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.@+";
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<AppRole>()
        .AddEntityFrameworkStores<MainDbContext>();

        return services;
    }
}