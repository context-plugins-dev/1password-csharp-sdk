using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Workflows;

/// <summary>
/// The inputs of the GetApiWorkflowsV1ByWorkflowIdRuns operation.
/// </summary>
public sealed record GetApiWorkflowsV1ByWorkflowIdRunsRequest
{
    public required string WorkflowId { get; init; }

    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>context.app.id</c>, <c>context.app.name</c>, <c>context.appUser.appId</c>, <c>context.appUser.appInstanceName</c>, <c>context.appUser.appName</c>, <c>context.appUser.id</c>, <c>context.appUser.primaryExternalEmail</c>, <c>context.appUser.primaryExternalId</c>, <c>context.appUser.userEmail</c>, <c>context.appUser.userId</c>, <c>context.appUser.userName</c>, <c>context.person.email</c>, <c>context.person.id</c>, <c>context.person.lineManager.email</c>, <c>context.person.lineManager.id</c>, <c>context.person.lineManager.name</c>, <c>context.person.name</c>, <c>context.task.appliesToItemId</c>, <c>context.task.appliesToItemName</c>, <c>context.task.appliesToType</c>, <c>context.task.assignedTo.email</c>, <c>context.task.assignedTo.id</c>, <c>context.task.assignedTo.name</c>, <c>context.task.description</c>, <c>context.task.id</c>, <c>context.task.owner.email</c>, <c>context.task.owner.id</c>, <c>context.task.owner.name</c>, <c>context.task.status</c>, <c>context.task.taskTypeId</c>, <c>context.task.title</c>, <c>createdBy.email</c>, <c>createdBy.name</c>, <c>createdBy.userId</c>, <c>id</c>, <c>lastModifiedBy.email</c>, <c>lastModifiedBy.name</c>, <c>lastModifiedBy.userId</c>, <c>status</c>, <c>steps[failed.message]</c>, <c>steps[id]</c>, <c>steps[status]</c></description></item>
    ///   <item><description><b>date:</b> <c>context.person.leavingDate</c>, <c>context.person.startDate</c>, <c>context.task.dueDate</c>, <c>createdDtm</c>, <c>lastModifiedDtm</c>, <c>steps[completed.dtm]</c>, <c>steps[failed.dtm]</c>, <c>steps[waiting.dtm]</c>, <c>steps[waiting.untilDtm]</c>, <c>waitingUntilDtm</c></description></item>
    ///   <item><description><b>boolean:</b> <c>deleted</c></description></item>
    /// </list>
    /// <para>
    ///
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>status eq "Waiting"</c> — Runs that are currently waiting for input</description></item>
    ///   <item><description><c>steps[status eq "Waiting"]</c> — Runs with a step that is waiting</description></item>
    ///   <item><description><c>context.person.email eq "new.starter@example.com"</c> — Runs whose context person has the given email</description></item>
    ///   <item><description><c>createdDtm ge "2022-01-01"</c> — Runs created on or after 1 Jan 2022</description></item>
    ///   <item><description><c>not (waitingUntilDtm pr)</c> — Runs that are not waiting until a future time</description></item>
    /// </list>
    /// </summary>
    public string? Filter { get; init; }

    /// <summary>
    /// Free-text search across the resource's displayable fields.
    /// </summary>
    public string? Q { get; init; }

    /// <summary>
    /// Only return items modified at or after this ISO-8601 timestamp.
    /// </summary>
    public DateTimeOffset? Since { get; init; }

    /// <summary>
    /// Only return items modified at or before this ISO-8601 timestamp.
    /// </summary>
    public DateTimeOffset? Until { get; init; }

    /// <summary>
    /// Opaque pagination cursor supplied by SaaS Manager via the <c>link</c> response header and the <c>next</c> field.
    /// </summary>
    public string? After { get; init; }

    /// <summary>
    /// Maximum number of items to return per page (default 100, maximum 1000).
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// A comma-separated list of workflow variable IDs whose values should be included in each run's context. Values are omitted unless requested here. Reading a secret (password) variable additionally requires the <c>Workflows.Runs.ReadSecrets</c> scope.
    /// </summary>
    public string? Variables { get; init; }
}
