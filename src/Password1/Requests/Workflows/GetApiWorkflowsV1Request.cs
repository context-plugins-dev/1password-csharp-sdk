using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Workflows;

/// <summary>
/// The inputs of the GetApiWorkflowsV1 operation.
/// </summary>
public sealed record GetApiWorkflowsV1Request
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>createdBy.email</c>, <c>createdBy.name</c>, <c>createdBy.userId</c>, <c>id</c>, <c>lastModifiedBy.email</c>, <c>lastModifiedBy.name</c>, <c>lastModifiedBy.userId</c>, <c>name</c>, <c>steps[customName]</c>, <c>steps[id]</c>, <c>steps[name]</c>, <c>steps[type]</c>, <c>trigger.dayOfWeek</c>, <c>trigger.id</c>, <c>trigger.name</c>, <c>trigger.period</c>, <c>trigger.type</c></description></item>
    ///   <item><description><b>number:</b> <c>trigger.everyNPeriods</c>, <c>trigger.hour</c></description></item>
    ///   <item><description><b>date:</b> <c>createdDtm</c>, <c>lastModifiedDtm</c>, <c>trigger.startDate</c></description></item>
    ///   <item><description><b>boolean:</b> <c>deleted</c>, <c>enabled</c></description></item>
    /// </list>
    /// <para>
    ///
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>name eq "Onboarding workflow"</c> — The workflow named "Onboarding workflow"</description></item>
    ///   <item><description><c>name sw "Contr"</c> — Workflows whose name starts with "Contr", e.g. "Contractor offboarding"</description></item>
    ///   <item><description><c>trigger.type eq "PersonFilter"</c> — Workflows triggered by a person filter</description></item>
    ///   <item><description><c>enabled eq true</c> — Workflows that are enabled</description></item>
    ///   <item><description><c>lastModifiedDtm ge "2022-01-01"</c> — Workflows modified on or after 1 Jan 2022</description></item>
    ///   <item><description><c>deleted eq true</c> — Show deleted workflows (excluded by default)</description></item>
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
}
