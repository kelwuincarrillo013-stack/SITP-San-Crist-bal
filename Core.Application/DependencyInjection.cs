using Core.Application.Persistence;
using Core.Application.Security;
using Core.Application.Services;
using Core.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application;

/// <summary>
/// Composición de la capa de aplicación: validadores FluentValidation (Scoped),
/// servicios de negocio y el hasheo de credenciales.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Validadores declarativos registrados por tipo genérico IValidator<TDto>.
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        services.AddScoped<IPasswordHasher, PasswordHasher>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRutaService, RutaService>();
        services.AddScoped<IIncidenciaService, IncidenciaService>();
        services.AddScoped<IAuditoriaService, AuditoriaService>();
        services.AddScoped<ICatalogoService, CatalogoService>();

        return services;
    }
}
