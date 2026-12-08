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
using Password1.Requests.Files;

namespace Password1.Api;

/// <summary>
/// Operations for listing and retrieving files attached to items.
/// </summary>
public sealed class Files
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Files(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get the content of a File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DownloadFileByIdError"/> when the server returns an error response.</exception>
    public Task<BinaryContent> DownloadFileById(DownloadFileByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}/files/{fileUuid}/content"),
            [
                new TemplateParam("vaultUuid", request.VaultUuid),
                new TemplateParam("itemUuid", request.ItemUuid),
                new TemplateParam("fileUuid", request.FileUuid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            DownloadFileByIdError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the details of a File
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="File"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDetailsOfFileByIdError"/> when the server returns an error response.</exception>
    public Task<File> GetDetailsOfFileById(GetDetailsOfFileByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}/files/{fileUuid}"),
            [
                new TemplateParam("vaultUuid", request.VaultUuid),
                new TemplateParam("itemUuid", request.ItemUuid),
                new TemplateParam("fileUuid", request.FileUuid),
            ],
            [new Param("inline_files", request.InlineFiles)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<File>(),
            GetDetailsOfFileByIdError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all the files inside an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="File"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetItemFilesError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<File>> GetItemFiles(GetItemFilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/vaults/{vaultUuid}/items/{itemUuid}/files"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [new Param("inline_files", request.InlineFiles)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<File>>(),
            GetItemFilesError.Response,
            _auth.ConnectToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Get File Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="File"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFileByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the metadata for a specific file attached to an item within the specified vault.
    /// </remarks>
    public Task<File> GetFileById(GetFileByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items/{itemUuid}/files/{fileUuid}"),
            [
                new TemplateParam("vaultUuid", request.VaultUuid),
                new TemplateParam("itemUuid", request.ItemUuid),
                new TemplateParam("fileUuid", request.FileUuid),
            ],
            [new Param("inline_files", request.InlineFiles)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<File>(),
            GetFileByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password Get File Content
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BinaryContent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetFileContentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the raw content of a specific file attached to an item within the specified vault. The response is the binary file content.
    /// </remarks>
    public Task<BinaryContent> GetFileContent(GetFileContentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi(
                "/v1/vaults/{vaultUuid}/items/{itemUuid}/files/{fileUuid}/content"),
            [
                new TemplateParam("vaultUuid", request.VaultUuid),
                new TemplateParam("itemUuid", request.ItemUuid),
                new TemplateParam("fileUuid", request.FileUuid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            BinaryResponse.Instance,
            GetFileContentError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// 1Password List Files Attached to an Item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="File"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListFilesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all files attached to the specified item within the given vault. Each file entry includes its unique identifier, name, size, and content path.
    /// </remarks>
    public Task<IReadOnlyList<File>> ListFiles(ListFilesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default1PasswordConnectActivityApi("/v1/vaults/{vaultUuid}/items/{itemUuid}/files"),
            [new TemplateParam("vaultUuid", request.VaultUuid), new TemplateParam("itemUuid", request.ItemUuid)],
            [new Param("inline_files", request.InlineFiles)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<File>>(),
            ListFilesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
