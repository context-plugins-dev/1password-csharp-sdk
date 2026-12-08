using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Password1.Core;
using Password1.Core.Authentication;
using Password1.Core.ErrorResponse;
using Password1.Core.Exceptions;
using Password1.Core.Request;
using Password1.Core.Response;

namespace Password1.Api;

/// <summary>
/// Operations for retrieving Prometheus-style metrics from the Connect server.
/// </summary>
public sealed class Metrics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Metrics(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Query server for exposed Prometheus metrics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// See Prometheus documentation for a complete data model.
    /// </remarks>
    public Task<string> GetPrometheusMetrics(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary1PasswordConnectHealthApi("/metrics"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            PlainTextResponse.CreateString(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
