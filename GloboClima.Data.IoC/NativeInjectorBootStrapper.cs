using GloboClima.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace GloboClima.Data.IoC;

public class NativeInjectorBootStrapper
{
    public static void RegisterServices(IServiceCollection services)
    {
        services.AddScoped<IFavoritoRepository, FavoritoRepository>();
    }
}