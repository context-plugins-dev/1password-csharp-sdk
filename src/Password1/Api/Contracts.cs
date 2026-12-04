using System;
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
using Password1.Requests.Contracts;

namespace Password1.Api;

/// <summary>
/// List and manage contracts.
/// </summary>
public sealed class Contracts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Contracts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a contract
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApiContractsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a contract by its SaaS Manager ID or by your own external ID.
    /// <para>
    /// <b>Required scope:</b> <c>Contracts.Write</c> (Write access to contracts)
    /// </para>
    /// </remarks>
    public Task DeleteApiContractsV1ById(DeleteApiContractsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/contracts/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteApiContractsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Contracts.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List contracts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContractPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiContractsV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the contracts in your organization. Use <c>filter</c> and
    /// <c>q</c> to narrow the results, and follow the <c>next</c> link (also provided in the
    /// <c>link</c> response header) to page through large result sets.
    /// <para>
    /// <b>Required scope:</b> <c>Contracts.Read</c> (Read-only access to contracts)
    /// </para>
    /// </remarks>
    public Task<ContractPage> GetApiContractsV1(GetApiContractsV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/contracts/v1"),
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
            JsonResponse.Create<ContractPage>(),
            GetApiContractsV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Contracts.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a contract
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contract"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiContractsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a single contract by its SaaS Manager ID or by your own external ID.
    /// <para>
    /// <b>Required scope:</b> <c>Contracts.Read</c> (Read-only access to contracts)
    /// </para>
    /// </remarks>
    public Task<Contract> GetApiContractsV1ById(GetApiContractsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/contracts/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Contract>(),
            GetApiContractsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Contracts.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create or update a contract
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Contract"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutApiContractsV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a contract, or updates an existing one matched by its <c>id</c> or your own
    /// <c>externalId</c>. Either all line items carry an <c>externalId</c> or none do. Set the
    /// business owner with <c>businessOwnerEmail</c>.
    /// <para>
    /// <b>Required scope:</b> <c>Contracts.Write</c> (Write access to contracts)
    /// </para>
    /// </remarks>
    public Task<Contract> PutApiContractsV1(PutApiContractsV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/contracts/v1"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Contract>(),
            PutApiContractsV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Contracts.Write")),
            requestOptions,
            cancellationToken);
}
