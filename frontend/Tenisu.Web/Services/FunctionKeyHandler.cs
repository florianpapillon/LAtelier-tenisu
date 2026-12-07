using Microsoft.Extensions.Options;
using Tenisu.Web.Configuration;

namespace Tenisu.Web.Services;

/// <summary>Ajoute la clé Azure Functions à chaque appel (autorisation de niveau Function).</summary>
public sealed class FunctionKeyHandler(IOptions<BackendOptions> options) : DelegatingHandler
{
    public const string HeaderName = "x-functions-key";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(options.Value.FunctionKey))
        {
            request.Headers.Add(HeaderName, options.Value.FunctionKey);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
