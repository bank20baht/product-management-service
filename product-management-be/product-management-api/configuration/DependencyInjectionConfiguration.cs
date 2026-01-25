using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using FluentValidation;
using MediatR;
using ProductManangent.DatabaseContext;
using ProductManangent.IRepository;
using ProductManangent.Repository;
using ProductManangent.Validator;
using Shared.DatabaseContext;
using Shared.IRepository;
using Shared.Repository;

namespace ProductManangent.Configuration;

[ExcludeFromCodeCoverage]
public static class DependencyInjectionConfiguration
{
    public static void ConfigureServices(IServiceCollection services, Configuration configuration)
    {

        var allowedOrigins = Environment.GetEnvironmentVariable("CORS_ORIGINS")?
            .Split(",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);


        services.AddCors(options =>
        {
            options.AddPolicy("AllowOrigin", policy =>
            {

                policy.WithOrigins(allowedOrigins ?? Array.Empty<string>())
                                   .AllowAnyMethod()
                                   .AllowAnyHeader()
                                   .AllowCredentials();
            });
        });

        services.AddMediatR(Assembly.GetExecutingAssembly());

        services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddSingleton(configuration);
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();

        services.AddValidatorsFromAssemblyContaining<AddProductCommandValidator>();
    }
}