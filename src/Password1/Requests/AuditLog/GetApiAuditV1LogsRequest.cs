using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.AuditLog;

/// <summary>
/// The inputs of the GetApiAuditV1Logs operation.
/// </summary>
public sealed record GetApiAuditV1LogsRequest
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>actor.alternateId</c>, <c>actor.detail</c>, <c>actor.displayName</c>, <c>actor.id</c>, <c>actor.type</c>, <c>client.ipAddress</c>, <c>details</c>, <c>eventType</c>, <c>target.alternateId</c>, <c>target.displayName</c>, <c>target.id</c>, <c>target.type</c></description></item>
    ///   <item><description><b>number:</b> <c>id</c>, <c>uuid</c></description></item>
    ///   <item><description><b>date:</b> <c>published</c></description></item>
    /// </list>
    /// <para>
    ///
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>eventType eq "employee_login_success"</c> — Successful login events</description></item>
    ///   <item><description><c>eventType sw "integration_"</c> — All integration-related events</description></item>
    ///   <item><description><c>actor.alternateId eq "john.doe@example.com"</c> — Events performed by this user</description></item>
    ///   <item><description><c>target.type eq "CustomerApp"</c> — Events whose target is an application</description></item>
    ///   <item><description><c>client.ipAddress eq "142.214.38.15"</c> — Events originating from this IP address</description></item>
    ///   <item><description><c>published ge "2024-01-01"</c> — Events published on or after 1 Jan 2024</description></item>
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
