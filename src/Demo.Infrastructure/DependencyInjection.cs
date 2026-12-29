using Demo.Application.Security;
using Demo.Domain.Interface;
using Demo.Infrastructure.Email;
using Demo.Infrastructure.Persistence;
using Demo.Infrastructure.Repositories;
using Demo.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        var jwtSection = configuration.GetSection("JwtSettings");
        var jwtSettings = new JwtSettings
        {
            Secret = jwtSection["Secret"]
                ?? throw new InvalidOperationException("Configuration 'JwtSettings:Secret' not found."),
            Issuer = jwtSection["Issuer"] ?? string.Empty, 
            Audience = jwtSection["Audience"] ?? string.Empty,
            ExpirationInMinutes = int.TryParse(jwtSection["ExpirationInMinutes"], out var exp) ? exp : 60
        };
        services.AddSingleton(jwtSettings);

        var emailSection = configuration.GetSection("EmailSettings");
        var emailSettings = new EmailSettings
        {
            Host = emailSection["Host"] ?? "smtp.gmail.com",
            Port = int.TryParse(emailSection["Port"], out var port) ? port : 587,
            Username = emailSection["Username"] ?? string.Empty,
            AppPassword = emailSection["AppPassword"] ?? string.Empty,
            FromName = emailSection["FromName"] ?? "Demo API"
        };
        services.AddSingleton(emailSettings);

        services.AddScoped<IIngredientRepository, IngredientRepository>();
        services.AddScoped<IPlatRepository, PlatRepository>();
        services.AddScoped<IRecetteRepository, RecetteRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}
