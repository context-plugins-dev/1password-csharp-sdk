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
using Password1.Requests.Accounts;

namespace Password1.Api;

/// <summary>
/// Operations for managing partner billing accounts for customers, including creating, retrieving, updating, and deleting billing accounts.
/// </summary>
public sealed class Accounts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Accounts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// 1Password Create a Partner Billing Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new third-party partner billing account for a customer through the partner billing service. Returns the activation token used to create a partner billing link for the customer to complete provisioning. Append the activation token to a 1Password partnership redemption link to create the customer's partner billing link.
    /// </remarks>
    public Task<Account> CreatePartnerAccount(CreatePartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/partners/accounts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            CreatePartnerAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Delete a Partner Billing Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deactivates and removes a customer's third-party billing account from the partner billing service. After deletion, GET requests will no longer return account information for the customer account UID.
    /// </remarks>
    public Task DeletePartnerAccount(DeletePartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/partners/accounts/{accountUid}"),
            [new TemplateParam("accountUid", request.AccountUid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeletePartnerAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Get Partner Billing Account Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details about a customer's partner billing account, including the account type, domain, status, activation token, and scheduled end date if applicable.
    /// </remarks>
    public Task<Account> GetPartnerAccount(GetPartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/partners/accounts/{accountUid}"),
            [new TemplateParam("accountUid", request.AccountUid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Account>(),
            GetPartnerAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Update a Partner Billing Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Account"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePartnerAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the date and time a customer's billing account is scheduled to be removed from the partner billing service. Use this endpoint to extend or shorten the billing period for a customer.
    /// </remarks>
    public Task<Account> UpdatePartnerAccount(UpdatePartnerAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/partners/accounts/{accountUid}"),
            [new TemplateParam("accountUid", request.AccountUid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Account>(),
            UpdatePartnerAccountError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
