using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Password1.Core;
using Password1.Core.Authentication;
using Password1.Core.Exceptions;
using Password1.Core.Models;
using Password1.Core.Request;
using Password1.Core.Response;
using Password1.Errors;
using Password1.Models;
using Password1.Requests.Items;

namespace Password1.Api;

/// <summary>
/// Operations for creating, reading, updating, and deleting items within vaults.
/// </summary>
public sealed class Items
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Items(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a new Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateVaultItemError"/> when the server returns an error response.</exception>
    public Task<FullItem> CreateVaultItem(CreateVaultItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items"),
            [new TemplateParam("vaultUuid", request.VaultUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FullItem>(),
            CreateVaultItemError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteVaultItemError"/> when the server returns an error response.</exception>
    public Task DeleteVaultItem(DeleteVaultItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteVaultItemError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the details of an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVaultItemByIdError"/> when the server returns an error response.</exception>
    public Task<FullItem> GetVaultItemById(GetVaultItemByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FullItem>(),
            GetVaultItemByIdError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all items for inside a Vault
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Item1PasswordConnectItemsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetVaultItemsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<Item1PasswordConnectItemsApi>> GetVaultItems(GetVaultItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items"),
            [new TemplateParam("vaultUuid", request.VaultUuid)],
            [new Param("filter", request.Filter)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Item1PasswordConnectItemsApi>>(),
            GetVaultItemsError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a subset of Item attributes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchVaultItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Applies a modified RFC6902 JSON Patch document to an Item or ItemField. This endpoint only supports <c>add</c>, <c>remove</c> and <c>replace</c> operations.
    /// <para>
    /// When modifying a specific ItemField, the ItemField's ID in the <c>path</c> attribute of the operation object: <c>/fields/{fieldId}</c>
    /// </para>
    /// </remarks>
    public Task<FullItem> PatchVaultItem(PatchVaultItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FullItem>(),
            PatchVaultItemError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateVaultItemError"/> when the server returns an error response.</exception>
    public Task<FullItem> UpdateVaultItem(UpdateVaultItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FullItem>(),
            UpdateVaultItemError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Create a New Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new item in the specified vault. The request body must include a FullItem object containing the information needed to create the item, including the vault reference, category, title, and fields.
    /// </remarks>
    public Task<FullItem> CreateItem(CreateItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items"),
            [new TemplateParam("vaultUuid", request.VaultUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FullItem>(),
            CreateItemError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Delete an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently deletes an item identified by its UUID from the specified vault. This action cannot be undone.
    /// </remarks>
    public Task DeleteItem(DeleteItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteItemError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Get Item Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetItemByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full details of an item identified by its UUID within the specified vault. This includes all fields, sections, URLs, and associated metadata.
    /// </remarks>
    public Task<FullItem> GetItemById(GetItemByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FullItem>(),
            GetItemByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password List Items in a Vault
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Item1PasswordConnectItemsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListItemsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of items stored in the specified vault. Results can be filtered by title using the filter query parameter. Each returned item includes basic metadata but not the full item details or field values.
    /// </remarks>
    public Task<IReadOnlyList<Item1PasswordConnectItemsApi>> ListItems(ListItemsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items"),
            [new TemplateParam("vaultUuid", request.VaultUuid)],
            [new Param("filter", request.Filter)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Item1PasswordConnectItemsApi>>(),
            ListItemsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Update an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Applies an add, remove, or replace operation on an item or the fields of an item using the RFC6902 JSON Patch document standard. This allows partial updates to items without replacing the entire object.
    /// </remarks>
    public Task<FullItem> PatchItem(PatchItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FullItem>(),
            PatchItemError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Replace an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FullItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ReplaceItemError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replaces an entire item with new fields and values in the specified vault. The request body must include a complete FullItem object that will replace the existing item.
    /// </remarks>
    public Task<FullItem> ReplaceItem(ReplaceItemRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items/{itemUuid}"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FullItem>(),
            ReplaceItemError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
