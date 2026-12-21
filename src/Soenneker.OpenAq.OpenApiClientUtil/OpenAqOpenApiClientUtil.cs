using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.OpenAq.HttpClients.Abstract;
using Soenneker.OpenAq.OpenApiClient;
using Soenneker.OpenAq.OpenApiClientUtil.Abstract;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.OpenAq.OpenApiClientUtil;

/// <inheritdoc cref="IOpenAqOpenApiClientUtil" />
public sealed class OpenAqOpenApiClientUtil : IOpenAqOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<OpenAqOpenApiClient> _client;

    public OpenAqOpenApiClientUtil(IOpenAqOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<OpenAqOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (IOpenAqOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            if (httpClient.BaseAddress is not null)
                requestAdapter.BaseUrl = httpClient.BaseAddress.ToString().TrimEnd('/');

            return new OpenAqOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<OpenAqOpenApiClient> Get(CancellationToken cancellationToken = default)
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
