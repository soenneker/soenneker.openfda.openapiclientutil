using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.OpenFda.HttpClients.Abstract;
using Soenneker.OpenFda.OpenApiClientUtil.Abstract;
using Soenneker.OpenFda.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.OpenFda.OpenApiClientUtil;

public sealed class OpenFdaOpenApiClientUtil : IOpenFdaOpenApiClientUtil
{
    private readonly AsyncSingleton<OpenFdaOpenApiClient> _client;

    public OpenFdaOpenApiClientUtil(IOpenFdaOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<OpenFdaOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new OpenFdaOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<OpenFdaOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
