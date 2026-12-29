using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.OpenFda.HttpClients.Registrars;
using Soenneker.OpenFda.OpenApiClientUtil.Abstract;

namespace Soenneker.OpenFda.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class OpenFdaOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="OpenFdaOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddOpenFdaOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddOpenFdaOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IOpenFdaOpenApiClientUtil, OpenFdaOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="OpenFdaOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddOpenFdaOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddOpenFdaOpenApiHttpClientAsSingleton()
                .TryAddScoped<IOpenFdaOpenApiClientUtil, OpenFdaOpenApiClientUtil>();

        return services;
    }
}
