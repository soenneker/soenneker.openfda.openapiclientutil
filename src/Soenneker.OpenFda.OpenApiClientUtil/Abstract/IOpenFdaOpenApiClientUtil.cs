using Soenneker.OpenFda.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.OpenFda.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IOpenFdaOpenApiClientUtil: IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached client for openFDA requests.</summary>
    ValueTask<OpenFdaOpenApiClient> Get(CancellationToken cancellationToken = default);
}
