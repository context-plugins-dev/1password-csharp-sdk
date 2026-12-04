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
using Password1.Requests.Teams;

namespace Password1.Api;

/// <summary>
/// List and manage teams and the team hierarchy.
/// </summary>
public sealed class Teams
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Teams(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApiPeopleV1TeamsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the team with the given ID, along with its descendants, and removes the
    /// corresponding memberships from people. Teams that are in use by integrations cannot be
    /// deleted.
    /// <para>
    /// <b>Required scope:</b> <c>People.Write</c> (Write access to people and teams)
    /// </para>
    /// </remarks>
    public Task DeleteApiPeopleV1TeamsById(DeleteApiPeopleV1TeamsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/teams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteApiPeopleV1TeamsByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Write")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamListItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiPeopleV1TeamsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fetches a single team by ID, including its parent team ID (if any).
    /// <para>
    /// <b>Required scope:</b> <c>People.Read</c> (Read-only access to people and teams)
    /// </para>
    /// </remarks>
    public Task<TeamListItem> GetApiPeopleV1TeamsById(GetApiPeopleV1TeamsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/teams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamListItem>(),
            GetApiPeopleV1TeamsByIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List teams
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamListItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiPeopleV1TeamsListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all teams as a flat list; each entry carries its parent team ID (if any).
    /// <para>
    /// <b>Required scope:</b> <c>People.Read</c> (Read-only access to people and teams)
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<TeamListItem>> GetApiPeopleV1TeamsList(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/teams/list"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamListItem>>(),
            GetApiPeopleV1TeamsListError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the team hierarchy
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamTree"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiPeopleV1TeamsTreeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all teams as a nested tree, starting from the root teams.
    /// <para>
    /// <b>Required scope:</b> <c>People.Read</c> (Read-only access to people and teams)
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<TeamTree>> GetApiPeopleV1TeamsTree(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/teams/tree"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamTree>>(),
            GetApiPeopleV1TeamsTreeError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create or update a team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamListItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutApiPeopleV1TeamsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new team when no ID is supplied (returns 201 with the created team), or updates
    /// an existing team's name and/or parent when an ID is supplied (returns 200). A team cannot
    /// be moved beneath one of its own descendants.
    /// <para>
    /// <b>Required scope:</b> <c>People.Write</c> (Write access to people and teams)
    /// </para>
    /// </remarks>
    public Task<TeamListItem> PutApiPeopleV1Teams(PutApiPeopleV1TeamsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/people/v1/teams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TeamListItem>(),
            PutApiPeopleV1TeamsError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("People.Write")),
            requestOptions,
            cancellationToken);
}
