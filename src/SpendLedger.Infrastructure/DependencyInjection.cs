using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SpendLedger.Application.Interfaces;
using SpendLedger.Infrastructure.Identity;
using SpendLedger.Infrastructure.Persistence;
using SpendLedger.Infrastructure.Services;

namespace SpendLedger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext is registered by Aspire (AddNpgsqlDbContext) in Program.cs.
        // Only register here as fallback when not using Aspire (e.g., tests).
        if (!services.Any(sd => sd.ServiceType == typeof(DbContextOptions<SpendLedgerDbContext>)))
        {
            services.AddDbContext<SpendLedgerDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection"),
                    npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(SpendLedgerDbContext).Assembly.FullName)));
        }

        // Register DbContext as IApplicationDbContext
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<SpendLedgerDbContext>());

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<SpendLedgerDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
