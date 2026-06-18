using UnitConversionAPI.Repositories;
using UnitConversionAPI.Repositories.Interfaces;
using UnitConversionAPI.Services;
using UnitConversionAPI.Services.Interfaces;

namespace UnitConversionAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectServices(
        this IServiceCollection services)
    {
        services.AddScoped<IConversionRepository,
            ConversionRepository>();

        services.AddScoped<IConversionService,
            ConversionService>();

        return services;
    }
}