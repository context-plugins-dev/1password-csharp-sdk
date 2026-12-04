using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Password1.Core;
using Password1.Core.Authentication;
using Password1.Core.ErrorResponse;
using Password1.Core.Exceptions;
using Password1.Core.Models;
using Password1.Core.Request;
using Password1.Core.Response;
using Password1.Errors;
using Password1.Models;
using Password1.Requests.AuthenticationApi;

namespace Password1.Api;

/// <summary>
/// Obtain an OAuth 2.0 access token. Use the Client Credentials flow for machine-to-machine access, or the Authorization Code flow to act on behalf of a user.
/// </summary>
public sealed class AuthenticationApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AuthenticationApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Authorize (Authorization Code flow)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Redirects the user to the SaaS Manager consent screen. After the user consents, the browser is redirected back to <c>redirect_uri</c> with a <c>code</c> (and <c>state</c>) query parameter, which you then exchange for a token at <c>/connect/token</c>. This is a browser-redirect endpoint, not a JSON API call.
    /// </remarks>
    public Task GetConnectAuthorize(GetConnectAuthorizeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/connect/authorize"),
            [],
            [
                new Param("response_type", request.ResponseType),
                new Param("client_id", request.ClientId),
                new Param("redirect_uri", request.RedirectUri),
                new Param("scope", request.Scope),
                new Param("state", request.State),
                new Param("prompt", request.Prompt),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Request an access token
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TokenResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostConnectTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Exchanges client credentials (or an authorization code / refresh token) for an access token. The client ID and secret are sent via HTTP Basic authentication. The body is <c>application/x-www-form-urlencoded</c>.
    /// <list type="bullet">
    ///   <item><description><b>Client Credentials:</b> <c>grant_type=client_credentials</c> (optional <c>scope</c>).</description></item>
    ///   <item><description><b>Authorization Code:</b> <c>grant_type=authorization_code</c> with <c>code</c> and <c>redirect_uri</c>.</description></item>
    ///   <item><description><b>Refresh:</b> <c>grant_type=refresh_token</c> with <c>refresh_token</c> (requires the <c>offline_access</c> scope).</description></item>
    /// </list>
    /// </remarks>
    public Task<TokenResponse> PostConnectToken(PostConnectTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/connect/token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("grant_type", request.GrantType),
                new Param("scope", request.Scope),
                new Param("code", request.Code),
                new Param("redirect_uri", request.RedirectUri),
                new Param("refresh_token", request.RefreshToken)),
            JsonResponse.Create<TokenResponse>(),
            PostConnectTokenError.Response,
            _auth.ClientBasicAuth,
            requestOptions,
            cancellationToken);
}
