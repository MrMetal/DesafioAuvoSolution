using GloboClimaApp.Data.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GloboClimaApp.Data.Configuration;

public class NativeInjectorBootstrapper
{
    public static void RegisterServices(IServiceCollection services)
    {
        //Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IClimaService, ClimaService>();
        services.AddScoped<IPaisService, PaisService>();
        services.AddScoped<IFavoritosService, FavoritosService>();

        //Auth Config
        services.AddAuthorizationCore();
        services.TryAddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
        services.AddScoped<CustomAuthStateProvider>();
    }
}