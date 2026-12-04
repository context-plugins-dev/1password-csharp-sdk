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
using Password1.Requests.Applications;

namespace Password1.Api;

/// <summary>
/// List, search and manage applications, and list the accounts (users) on an application.
/// </summary>
public sealed class Applications
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Applications(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomerAppPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAppsV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the applications in your organization. Use <c>filter</c> and
    /// <c>q</c> to narrow the results, and follow the <c>next</c> link (also provided in the
    /// <c>link</c> response header) to page through large result sets.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Read</c> (Read-only access to applications)
    /// </para>
    /// </remarks>
    public Task<CustomerAppPage> GetApiAppsV1(GetApiAppsV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1"),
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
            JsonResponse.Create<CustomerAppPage>(),
            GetApiAppsV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="App"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAppsV1ByAppIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a single application (a managed SaaS app in your organization) by its ID.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Read</c> (Read-only access to applications)
    /// </para>
    /// </remarks>
    public Task<App> GetApiAppsV1ByAppId(GetApiAppsV1ByAppIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1/{appId}"),
            [new TemplateParam("appId", request.AppId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<App>(),
            GetApiAppsV1ByAppIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List application accounts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomerAppUserPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAppsV1ByAppIdUsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the accounts (users) on a given application. Follow the
    /// <c>next</c> link to page through large result sets.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Users.Read</c> (Read-only access to application accounts)
    /// </para>
    /// </remarks>
    public Task<CustomerAppUserPage> GetApiAppsV1ByAppIdUsers(GetApiAppsV1ByAppIdUsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1/{appId}/users"),
            [new TemplateParam("appId", request.AppId)],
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
            JsonResponse.Create<CustomerAppUserPage>(),
            GetApiAppsV1ByAppIdUsersError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Users.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get application categories
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HierarchicalTag"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAppsV1CategoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the application category tags as a nested hierarchy.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Read</c> (Read-only access to applications)
    /// </para>
    /// </remarks>
    public Task<HierarchicalTag> GetApiAppsV1Categories(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1/categories"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<HierarchicalTag>(),
            GetApiAppsV1CategoriesError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List application custom fields
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomerAppFieldPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiAppsV1CustomfieldsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the application custom fields defined for your organization. Use the field
    /// <c>lookupKey</c> values as the keys of the <c>customFields</c> object when creating or
    /// updating an application.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Read</c> (Read-only access to applications)
    /// </para>
    /// </remarks>
    public Task<CustomerAppFieldPage> GetApiAppsV1Customfields(GetApiAppsV1CustomfieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1/customfields"),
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
            JsonResponse.Create<CustomerAppFieldPage>(),
            GetApiAppsV1CustomfieldsError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update selected details of an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="App"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchApiAppsV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates an application: only the fields present in the request body are changed.
    /// Omitting a field leaves it untouched, whereas sending an explicit <c>null</c> clears it. At
    /// least one field must be supplied.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Write</c> (Write access to applications)
    /// </para>
    /// </remarks>
    public Task<App> PatchApiAppsV1ById(PatchApiAppsV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<App>(),
            PatchApiAppsV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="App"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostApiAppsV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds a managed application to your organization. Identify the underlying app with either
    /// <c>globalAppId</c> or <c>globalAppName</c> (exactly one is required). When supplying a name
    /// that does not match an app in the global catalog, supply <c>vendorName</c> and a new local
    /// vendor is created. Returns 409 if the application already exists.
    /// <para>
    /// <b>Required scope:</b> <c>Apps.Write</c> (Write access to applications)
    /// </para>
    /// </remarks>
    public Task<App> PostApiAppsV1(PostApiAppsV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/apps/v1"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<App>(),
            PostApiAppsV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Apps.Write")),
            requestOptions,
            cancellationToken);
}
