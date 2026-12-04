using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Password1.Core;
using Password1.Core.Authentication;
using Password1.Core.Exceptions;
using Password1.Core.Extensions;
using Password1.Core.Models;
using Password1.Core.Request;
using Password1.Core.Response;
using Password1.Errors;
using Password1.Models;
using Password1.Requests.AuditLog;

namespace Password1.Api;

/// <summary>
/// Read your organization's audit log: a continuous, filterable stream of events.
/// </summary>
public sealed class AuditLog
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AuditLog(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// List audit log events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LogEvents"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAuditV1LogsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns audit log events for your organization, oldest first.
    /// <para>
    /// The audit log is a continuous, append-only stream. Pagination is cursor-based but differs
    /// from the rest of the SaaS Manager API: the response's <c>next</c> field (and the <c>link</c> response
    /// header, <c>rel="next"</c>) always returns a cursor URL — even on the last page — so you can keep
    /// following it to receive new events as they are written. Page until no further <c>results</c> are
    /// returned, then poll the same <c>next</c> URL periodically to pick up new events.
    /// </para>
    /// <para>
    /// Narrow results with <c>since</c>/<c>until</c> (a time window — by default the last 7 days),
    /// a SCIM-style <c>filter</c> (all operators except <c>[ ]</c>), or a free-text <c>q</c> query (matches the
    /// actor/target name, target email, and exactly matches event ID, event type, target ID and
    /// target type). Use <c>sortOrder=DESCENDING</c> to return newest events first. <c>limit</c> defaults to
    /// 100 (maximum 1000).
    /// </para>
    /// </remarks>
    public Task<LogEvents> GetApiAuditV1Logs(GetApiAuditV1LogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/audit/v1/logs"),
            [],
            [
                new Param("filter", request.Filter),
                new Param("q", request.Q),
                new Param("since", request.Since?.ToIso8601()),
                new Param("until", request.Until?.ToIso8601()),
                new Param("after", request.After),
                new Param("limit", request.Limit),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LogEvents>(),
            GetApiAuditV1LogsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
