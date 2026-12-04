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
using Password1.Requests.Workflows;

namespace Password1.Api;

/// <summary>
/// List workflows (with their triggers and steps), list their runs, and fire signals on steps that are waiting for input.
/// </summary>
public sealed class Workflows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Workflows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkflowPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiWorkflowsV1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the published workflows in your organization, including each
    /// workflow's trigger and steps. Use <c>filter</c> and <c>q</c> to narrow the results, and
    /// follow the <c>next</c> link (also provided in the <c>link</c> response header) to page
    /// through large result sets.
    /// <para>
    /// <b>Required scope:</b> <c>Workflows.Read</c> (Read-only access to workflow definitions)
    /// </para>
    /// </remarks>
    public Task<WorkflowPage> GetApiWorkflowsV1(GetApiWorkflowsV1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/workflows/v1"),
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
            JsonResponse.Create<WorkflowPage>(),
            GetApiWorkflowsV1Error.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Workflows.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkflowPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiWorkflowsV1ByWorkflowIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the published workflow with the given ID, including its trigger and steps. The
    /// workflow is returned inside a one-item result page (empty if no workflow has that ID).
    /// <para>
    /// <b>Required scope:</b> <c>Workflows.Read</c> (Read-only access to workflow definitions)
    /// </para>
    /// </remarks>
    public Task<WorkflowPage> GetApiWorkflowsV1ByWorkflowId(GetApiWorkflowsV1ByWorkflowIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/workflows/v1/{workflowId}"),
            [new TemplateParam("workflowId", request.WorkflowId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkflowPage>(),
            GetApiWorkflowsV1ByWorkflowIdError.Response,
            AuthScheme.Any(_auth.Oauth2AuthorizationCode, _auth.Oauth2ClientCredentials.ForScopes("Workflows.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List workflow runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkflowRunPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiWorkflowsV1ByWorkflowIdRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a paginated list of the runs (individual executions) of a workflow, including the
    /// run's context, current step states and any waiting actions. Use <c>filter</c> and
    /// <c>q</c> to narrow the results, and follow the <c>next</c> link to page through large
    /// result sets.
    /// <para>
    /// <b>Variables:</b> workflow variable values are not returned by default. Pass the
    /// <c>variables</c> query parameter — a comma-separated list of variable IDs — to include
    /// those variables' values in each run's context. Reading the value of a <b>secret</b> (password)
    /// variable additionally requires the <c>Workflows.Runs.ReadSecrets</c> scope; requesting a
    /// secret variable without it returns <c>401</c>.
    /// </para>
    /// <para>
    /// <b>Required scope:</b> <c>Workflows.Runs.Read</c> (Read-only access to workflow runs)
    /// </para>
    /// </remarks>
    public Task<WorkflowRunPage> GetApiWorkflowsV1ByWorkflowIdRuns(GetApiWorkflowsV1ByWorkflowIdRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/workflows/v1/{workflowId}/runs"),
            [new TemplateParam("workflowId", request.WorkflowId)],
            [
                new Param("filter", request.Filter),
                new Param("q", request.Q),
                new Param("since", request.Since?.ToIso8601()),
                new Param("until", request.Until?.ToIso8601()),
                new Param("after", request.After),
                new Param("limit", request.Limit),
                new Param("variables", request.Variables),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkflowRunPage>(),
            GetApiWorkflowsV1ByWorkflowIdRunsError.Response,
            AuthScheme.Any(
                _auth.Oauth2AuthorizationCode,
                _auth.Oauth2ClientCredentials.ForScopes("Workflows.Runs.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a workflow run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WorkflowRunPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the run with the given ID for the workflow, including its context and step states,
    /// inside a one-item result page (empty if no run has that ID). The <c>variables</c> query
    /// parameter and the <c>Workflows.Runs.ReadSecrets</c> scope behave as for listing runs.
    /// <para>
    /// <b>Required scope:</b> <c>Workflows.Runs.Read</c> (Read-only access to workflow runs)
    /// </para>
    /// </remarks>
    public Task<WorkflowRunPage> GetApiWorkflowsV1ByWorkflowIdRunsByRunId(GetApiWorkflowsV1ByWorkflowIdRunsByRunIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi("/api/workflows/v1/{workflowId}/runs/{runId}"),
            [new TemplateParam("workflowId", request.WorkflowId), new TemplateParam("runId", request.RunId)],
            [new Param("variables", request.Variables)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WorkflowRunPage>(),
            GetApiWorkflowsV1ByWorkflowIdRunsByRunIdError.Response,
            AuthScheme.Any(
                _auth.Oauth2AuthorizationCode,
                _auth.Oauth2ClientCredentials.ForScopes("Workflows.Runs.Read")),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fire a signal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fires a named signal (for example an approval or rejection) on a workflow step that is
    /// currently waiting for input, allowing the run to continue. The valid signals for a waiting
    /// step — and the URL to call to fire each one — are listed under the step's <c>waiting.actions</c>
    /// in the run's response, so a client can simply <c>POST</c> to the supplied <c>href</c>.
    /// <para>
    /// Returns <c>200</c> when the signal was fired and the run advanced. Returns <c>409</c> if the
    /// step is no longer waiting (for example it has already been signalled or has timed out), and
    /// <c>404</c> if the run or workflow cannot be found.
    /// </para>
    /// <para>
    /// <b>Required scope:</b> <c>Workflows.Runs.Execute</c> (Execute workflow run actions)
    /// </para>
    /// </remarks>
    public Task PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalName(PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSaaSManagerApplicationsApi(
                "/api/workflows/v1/{workflowId}/runs/{runId}/firedSignals/{activityId}/{signalName}"),
            [
                new TemplateParam("workflowId", request.WorkflowId),
                new TemplateParam("runId", request.RunId),
                new TemplateParam("activityId", request.ActivityId),
                new TemplateParam("signalName", request.SignalName),
            ],
            [new Param("iterationId", request.IterationId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            PostApiWorkflowsV1ByWorkflowIdRunsByRunIdFiredSignalsByActivityIdBySignalNameError.Response,
            AuthScheme.Any(
                _auth.Oauth2AuthorizationCode,
                _auth.Oauth2ClientCredentials.ForScopes("Workflows.Runs.Execute")),
            requestOptions,
            cancellationToken);
}
