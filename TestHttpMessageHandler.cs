using System.Net;

namespace RestApiAutomation.Tests;

internal class TestHttpMessageHandler : HttpMessageHandler
{
    public string? AuthorizationHeader { get; private set; }

    public string? RequestIdHeader { get; private set; }

    public string? AcceptHeader { get; private set; }
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        AuthorizationHeader = request.Headers.Authorization?.ToString();
        AcceptHeader = request.Headers.Accept.ToString();
        RequestIdHeader = request.Headers
        .FirstOrDefault(h => h.Key == "X-Request-Id")
        .Value?
        .FirstOrDefault();
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}