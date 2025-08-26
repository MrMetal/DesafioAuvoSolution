using FluentValidation;
using GloboClima.Data.IoC;
using GloboClima.Data.UoW;
using GloboClima.Domain.Interfaces;
using GloboClima.Domain.Notifications;
using GloboClima.Endpoints.Climas;
using GloboClima.Endpoints.Favoritos;
using GloboClima.Endpoints.Paises;
using GloboClima.Shared.Requests;
using GloboClima.Shared.Validations;

namespace GloboClima.Configurations;

public static class DependencyInjectionConfig
{
    public static void AddDependencyInjectionConfiguration(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<INotificador, Notificador>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<GetClimaEndpoint>();
        services.AddScoped<PostFavoritarEndpoint>();
        services.AddScoped<DeleteFavoritoEndpoint>();
        services.AddScoped<GetPaisEndpoint>();

        services.AddScoped<IValidator<FavoritoRequest>, FavoritoValidation>();

        NativeInjectorBootStrapper.RegisterServices(services);
    }
}