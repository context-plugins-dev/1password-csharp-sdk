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
using Password1.Requests.People;

namespace Password1.Api;

/// <summary>
/// List, search and manage the people in your organization.
/// </summary>
public sealed class People
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal People(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List people
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PersonPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiPeopleV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the people in your organization. Use <c>filter</c> and
    /// <c>q</c> to narrow the results, and follow the <c>next</c> link (also provided in the
    /// <c>link</c> response header) to page through large result sets.
    /// <para>
    /// <b>Required scope:</b> <c>People.Read</c> (Read-only access to people and teams)
    /// </para>
    /// </remarks>
    public Task<PersonPage> GetApiPeopleV1(GetApiPeopleV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1"),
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
            JsonResponse.Create<PersonPage>(),
            GetApiPeopleV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a person
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Person"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiPeopleV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a single person by their SaaS Manager ID (a UUID) or by email address. If an email
    /// address matches more than one person a 409 Conflict is returned.
    /// <para>
    /// <b>Required scope:</b> <c>People.Read</c> (Read-only access to people and teams)
    /// </para>
    /// </remarks>
    public Task<Person> GetApiPeopleV1ById(GetApiPeopleV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Person>(),
            GetApiPeopleV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List a person's applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PersonAppPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiPeopleV1ByIdAppsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the applications a person has an account on, identified by their
    /// SaaS Manager ID or email address. If an email address matches more than one person a 409
    /// Conflict is returned.
    /// <para>
    /// <b>Required scope:</b> <c>People.Read</c> (Read-only access to people and teams)
    /// </para>
    /// </remarks>
    public Task<PersonAppPage> GetApiPeopleV1ByIdApps(GetApiPeopleV1ByIdAppsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/{id}/apps"),
            [new TemplateParam("id", request.Id)],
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
            JsonResponse.Create<PersonAppPage>(),
            GetApiPeopleV1ByIdAppsError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update selected details of a person
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Person"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchApiPeopleV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially updates a person: only the fields present in the request body are changed.
    /// Omitting a field leaves it untouched, whereas sending an explicit <c>null</c> clears it.
    /// At least one field must be supplied.
    /// <para>
    /// <b>Required scope:</b> <c>People.Write</c> (Write access to people and teams)
    /// </para>
    /// </remarks>
    public Task<Person> PatchApiPeopleV1ById(PatchApiPeopleV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Person>(),
            PatchApiPeopleV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create or replace a person
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Person"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutApiPeopleV1ByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new person, or fully replaces an existing one when an ID is supplied (in the
    /// route or in the body). When creating, the email address must not already be in use.
    /// Set the line manager with lineManagerId or lineManagerEmail. Team membership is replaced
    /// wholesale: supply either teams (by ID or name) or teamIds (not both) — omitting both
    /// removes the person's manually-assigned teams.
    /// <para>
    /// <b>Required scope:</b> <c>People.Write</c> (Write access to people and teams)
    /// </para>
    /// </remarks>
    public Task<Person> PutApiPeopleV1ById(PutApiPeopleV1ByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Person>(),
            PutApiPeopleV1ByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Write")),
            requestOptions,
            cancellationToken);
}
