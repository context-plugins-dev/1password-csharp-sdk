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
using Password1.Requests.Devices;

namespace Password1.Api;

/// <summary>
/// List and manage devices. The endpoints live under <c>/api/assets</c>.
/// </summary>
public sealed class Devices
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Devices(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApiAssetsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the device with the given SaaS Manager ID.
    /// <para>
    /// <b>Required scope:</b> <c>Assets.Write</c> (Write access to devices)
    /// </para>
    /// </remarks>
    public Task DeleteApiAssetsV1ById(DeleteApiAssetsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/assets/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteApiAssetsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Assets.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List devices
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DevicePage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAssetsV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the devices in your organization. Use <c>filter</c> and
    /// <c>q</c> to narrow the results, and follow the <c>next</c> link (also provided in the
    /// <c>link</c> response header) to page through large result sets.
    /// <para>
    /// <b>Required scope:</b> <c>Assets.Read</c> (Read-only access to devices)
    /// </para>
    /// </remarks>
    public Task<DevicePage> GetApiAssetsV1(GetApiAssetsV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/assets/v1"),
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
            JsonResponse.Create<DevicePage>(),
            GetApiAssetsV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Assets.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Device"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAssetsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a single device by its SaaS Manager ID.
    /// <para>
    /// <b>Required scope:</b> <c>Assets.Read</c> (Read-only access to devices)
    /// </para>
    /// </remarks>
    public Task<Device> GetApiAssetsV1ById(GetApiAssetsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/assets/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Device>(),
            GetApiAssetsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Assets.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List device custom fields
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeviceCustomFieldPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAssetsV1CustomfieldsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the device custom fields defined for your organization. Use the field
    /// <c>lookupKey</c> values as the keys of the <c>customFields</c> object when creating or
    /// updating a device.
    /// <para>
    /// <b>Required scope:</b> <c>Assets.Read</c> (Read-only access to devices)
    /// </para>
    /// </remarks>
    public Task<DeviceCustomFieldPage> GetApiAssetsV1Customfields(GetApiAssetsV1CustomfieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/assets/v1/customfields"),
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
            JsonResponse.Create<DeviceCustomFieldPage>(),
            GetApiAssetsV1CustomfieldsError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Assets.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update selected details of a device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Device"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchApiAssetsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates a device: only the fields present in the request body are changed. Omitting
    /// a field leaves it untouched, whereas sending an explicit <c>null</c> clears it. At least one
    /// field must be supplied.
    /// <para>
    /// <b>Required scope:</b> <c>Assets.Write</c> (Write access to devices)
    /// </para>
    /// </remarks>
    public Task<Device> PatchApiAssetsV1ById(PatchApiAssetsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/assets/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Device>(),
            PatchApiAssetsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Assets.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create or replace a device
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Device"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutApiAssetsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new device, or fully replaces an existing one when an ID is supplied (in the route
    /// or in the body). When creating, <c>hardwareVendor</c> and <c>modelName</c> are required.
    /// Assign the device to a person with <c>assignedToEmail</c> and to a location with
    /// <c>locationName</c> (a location is created if needed). <c>netPrice</c> is converted to your
    /// base currency.
    /// <para>
    /// <b>Required scope:</b> <c>Assets.Write</c> (Write access to devices)
    /// </para>
    /// </remarks>
    public Task<Device> PutApiAssetsV1ById(PutApiAssetsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/assets/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Device>(),
            PutApiAssetsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Assets.Write")),
            requestOptions,
            cancellationToken);
}
