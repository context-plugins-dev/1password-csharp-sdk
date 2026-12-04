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
using Password1.Requests.Scim;

namespace Password1.Api;

/// <summary>
/// Provision and manage users via the SCIM 2.0 protocol (RFC 7644). These endpoints follow the SCIM standard rather than the conventions used by the rest of the SaaS Manager API: they use <c>startIndex</c>/<c>count</c> paging, return a SCIM <c>ListResponse</c> envelope, identify schemas with <c>urn:</c> URIs, and exchange <c>application/scim+json</c>. The <c>ResourceTypes</c> endpoints support SCIM discovery (RFC 7643).
/// </summary>
public sealed class Scim
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Scim(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApiScimV2UsersByUserIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes a user's SaaS Manager access, following the SCIM 2.0 protocol (RFC 7644). Returns
    /// 204 No Content on success. System-managed and EPM-managed users cannot be deleted (400).
    /// <para>
    /// <b>Required scope:</b> <c>Users.Write</c> (Write access to users with access to SaaS Manager)
    /// </para>
    /// </remarks>
    public Task DeleteApiScimV2UsersByUserId(DeleteApiScimV2UsersByUserIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/Users/{userId}"),
            [new TemplateParam("userId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteApiScimV2UsersByUserIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Users.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List resource types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimResourceTypeScimListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the SCIM 2.0 resource types this provider exposes (RFC 7643), in a SCIM <c>ListResponse</c>
    /// envelope. SCIM clients read this during discovery. Per the SCIM standard, supplying a <c>filter</c>
    /// is not permitted.
    /// </remarks>
    public Task<ScimResourceTypeScimListResponse> GetApiScimV2ResourceTypes(GetApiScimV2ResourceTypesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/ResourceTypes"),
            [],
            [new Param("filter", request.Filter)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScimResourceTypeScimListResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the User resource type
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimResourceType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the SCIM 2.0 "User" resource type definition (RFC 7643).
    /// </remarks>
    public Task<ScimResourceType> GetApiScimV2ResourceTypesUser(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/ResourceTypes/User"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScimResourceType>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimUserScimListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiScimV2UsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists users with SaaS Manager access, following the SCIM 2.0 protocol (RFC 7644). Results
    /// are returned in a SCIM <c>ListResponse</c> envelope (<c>totalResults</c>, <c>itemsPerPage</c>,
    /// <c>startIndex</c>, <c>Resources</c>).
    /// <para>
    /// Paging is SCIM-style — 1-based <c>startIndex</c> plus <c>count</c> (default and maximum 100) — not
    /// the cursor paging used elsewhere in the SaaS Manager API. An optional SCIM <c>filter</c>
    /// expression (e.g. <c>userName eq "john.doe@example.com"</c>) narrows the results.
    /// </para>
    /// </remarks>
    public Task<ScimUserScimListResponse> GetApiScimV2Users(GetApiScimV2UsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/Users"),
            [],
            [
                new Param("startIndex", request.StartIndex),
                new Param("count", request.Count),
                new Param("filter", request.Filter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScimUserScimListResponse>(),
            GetApiScimV2UsersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimUser"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiScimV2UsersByUserIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a single user by SCIM resource ID, following the SCIM 2.0 protocol (RFC 7644).
    /// </remarks>
    public Task<ScimUser> GetApiScimV2UsersByUserId(GetApiScimV2UsersByUserIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/Users/{userId}"),
            [new TemplateParam("userId", request.UserId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ScimUser>(),
            GetApiScimV2UsersByUserIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimUser"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchApiScimV2UsersByUserIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Applies a SCIM PATCH operation set to a user, following the SCIM 2.0 protocol (RFC 7644).
    /// The request body must use the SCIM PatchOp schema
    /// (<c>urn:ietf:params:scim:api:messages:2.0:PatchOp</c>) and supply one or more <c>add</c>/<c>replace</c>/
    /// <c>remove</c> operations, each with a <c>path</c>. <c>userName</c> is immutable. EPM-managed and
    /// system-managed users cannot be modified (403).
    /// <para>
    /// <b>Required scope:</b> <c>Users.Write</c> (Write access to users with access to SaaS Manager)
    /// </para>
    /// </remarks>
    public Task<ScimUser> PatchApiScimV2UsersByUserId(PatchApiScimV2UsersByUserIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/Users/{userId}"),
            [new TemplateParam("userId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScimUser>(),
            PatchApiScimV2UsersByUserIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Users.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimUser"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostApiScimV2UsersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a user, following the SCIM 2.0 protocol (RFC 7644). <c>userName</c> is required and must
    /// belong to a domain verified for your organization; it must not already be in use (a
    /// duplicate returns 409). Server-controlled fields (<c>id</c>, <c>meta</c>) are ignored on the request
    /// and set by the service. Returns 201 with the created user and a <c>Location</c> header.
    /// <para>
    /// <b>Required scope:</b> <c>Users.Write</c> (Write access to users with access to SaaS Manager)
    /// </para>
    /// </remarks>
    public Task<ScimUser> PostApiScimV2Users(PostApiScimV2UsersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/Users"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScimUser>(),
            PostApiScimV2UsersError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Users.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replace a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScimUser"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutApiScimV2UsersByUserIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Replaces a user's attributes, following the SCIM 2.0 protocol (RFC 7644). Server-controlled
    /// fields (<c>id</c>, <c>meta</c>) are ignored on the request. EPM-managed and system-managed users, and
    /// users shared across multiple organizations, cannot be modified (403).
    /// <para>
    /// <b>Required scope:</b> <c>Users.Write</c> (Write access to users with access to SaaS Manager)
    /// </para>
    /// </remarks>
    public Task<ScimUser> PutApiScimV2UsersByUserId(PutApiScimV2UsersByUserIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/scim/v2/Users/{userId}"),
            [new TemplateParam("userId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ScimUser>(),
            PutApiScimV2UsersByUserIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Users.Write")),
            requestOptions,
            cancellationToken);
}
