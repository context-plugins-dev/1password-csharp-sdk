using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Password1.Core;
using Password1.Core.Exceptions;
using Password1.Core.Models;
using Password1.Core.Request;
using Password1.Core.Response;
using Password1.Errors;
using Password1.Models;
using Password1.Requests.Activity;

namespace Password1.Api;

/// <summary>
/// Operations for listing API requests made to the Connect server.
/// </summary>
public sealed class Activity
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Activity(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// 1Password List API Activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ApiRequestModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListActivityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of API requests that have been made to the Connect server. Each activity entry includes the request method, path, timestamp, and result status.
    /// </remarks>
    public Task<IReadOnlyList<ApiRequestModel>> ListActivity(ListActivityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectServerActivityApi("/v1/activity"),
            [],
            [new Param("limit", request.Limit), new Param("offset", request.Offset)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ApiRequestModel>>(),
            ListActivityError.Response,
            _auth.BearerAuth1PasswordConnectServerActivityApi,
            requestOptions,
            cancellationToken);
}
