
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using HospitalManagement.Application.Interfaces;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Infrastructure.Identity;
using HospitalManagement.Infrastructure.Repositories;
using HospitalManagement.Infrastructure.Services;

namespace HospitalManagement.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Database Configuration
        services.AddDbContext<HospitalDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions =>
                    sqlOptions.MigrationsAssembly(
                        typeof(HospitalDbContext).Assembly.FullName
                    )
            ));

        // 2. ASP.NET Core Identity Configuration
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            // Password Requirements
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;

            // User Requirements
            options.User.RequireUniqueEmail = true;

            // Account Lockout Settings
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan =
                TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<HospitalDbContext>()
        .AddDefaultTokenProviders();

        // 3. Patient Repository Registration
        services.AddScoped<IPatientRepository, PatientRepository>();

        // 4. Authentication Service Registration
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
