using System.Net;
using System.Text;

namespace Tenisu.Web.Tests.TestSupport;

internal sealed class StubHttpHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
{
    public HttpRequestMessage? Request { get; private set; }

    public string? RequestBody { get; private set; }

    public static StubHttpHandler Json(HttpStatusCode status, string json, string mediaType = "application/json") =>
        new(() => new HttpResponseMessage(status) { Content = new StringContent(json, Encoding.UTF8, mediaType) });

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Request = request;
        RequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        return respond();
    }
}
