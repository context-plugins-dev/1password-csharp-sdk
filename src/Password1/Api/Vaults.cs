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
using Password1.Requests.Vaults;

namespace Password1.Api;

/// <summary>
/// Operations for listing and retrieving vaults available to the Connect server.
/// </summary>
public sealed class Vaults
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Vaults(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Vault details and metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Vault1PasswordConnectServerVaultsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVaultById1Error"/> when the server returns an error response.</exception>
    public Task<Vault1PasswordConnectServerVaultsApi> GetVaultById1(GetVaultById1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary1PasswordConnectHealthApi("/vaults/{vaultUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Vault1PasswordConnectServerVaultsApi>(),
            GetVaultById1Error.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all Vaults
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Vault1PasswordConnectServerVaultsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVaultsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<Vault1PasswordConnectServerVaultsApi>> GetVaults(GetVaultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary1PasswordConnectHealthApi("/vaults"),
            [],
            [new Param("filter", request.Filter)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Vault1PasswordConnectServerVaultsApi>>(),
            GetVaultsError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Get Vault Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Vault1PasswordConnectServerVaultsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVaultByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a specific vault identified by its UUID, including its name, description, attribute version, content version, and item count.
    /// </remarks>
    public Task<Vault1PasswordConnectServerVaultsApi> GetVaultById(GetVaultByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary1PasswordConnectHealthApi("/v1/vaults/{vaultUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Vault1PasswordConnectServerVaultsApi>(),
            GetVaultByIdError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password List Vaults
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Vault1PasswordConnectServerVaultsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListVaultsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all vaults the Connect server has been authorized to access. Each vault includes its unique identifier, name, description, and attribute version.
    /// </remarks>
    public Task<IReadOnlyList<Vault1PasswordConnectServerVaultsApi>> ListVaults(ListVaultsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Secondary1PasswordConnectHealthApi("/v1/vaults"),
            [],
            [new Param("filter", request.Filter)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Vault1PasswordConnectServerVaultsApi>>(),
            ListVaultsError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);
}
