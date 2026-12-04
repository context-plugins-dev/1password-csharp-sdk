using System;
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
using Password1.Requests.SignInAttempts;

namespace Password1.Api;

/// <summary>
/// Retrieve information about sign-in attempts to 1Password accounts, including the name and IP address of the user who attempted to sign in, when the attempt was made, and for failed attempts the cause of failure.
/// </summary>
public sealed class SignInAttempts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SignInAttempts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// 1Password List Sign-in Attempts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SignInAttemptResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSignInAttemptsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about sign-in attempts to 1Password accounts. Each record includes the name and IP address of the user who attempted to sign in, when the attempt was made, the type of sign-in, the country, and for failed attempts the cause of failure. The request must include either a cursor from a previous response or a ResetCursor object with a start time.
    /// </remarks>
    public Task<SignInAttemptResponse> ListSignInAttemptsV2(ListSignInAttemptsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordEventsAuditEventsApi("/api/v2/signinattempts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SignInAttemptResponse>(),
            ListSignInAttemptsV2Error.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
