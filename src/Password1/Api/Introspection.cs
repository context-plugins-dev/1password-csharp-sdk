using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Password1.Core;
using Password1.Core.Exceptions;
using Password1.Core.Request;
using Password1.Core.Response;
using Password1.Errors;
using Password1.Models;

namespace Password1.Api;

/// <summary>
/// Retrieve information about the authentication token being used, including its features and permissions.
/// </summary>
public sealed class Introspection
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Introspection(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// 1Password Introspect Authentication Token
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TokenIntrospection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="IntrospectTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the token used for authentication, including its UUID, features, and the account it belongs to.
    /// </remarks>
    public Task<TokenIntrospection> IntrospectToken(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordEventsAuditEventsApi("/api/v1/introspect"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TokenIntrospection>(),
            IntrospectTokenError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
