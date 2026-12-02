using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Applications;

/// <summary>
/// The inputs of the GetApiAppsV1ByAppIdUsers operation.
/// </summary>
public sealed record GetApiAppsV1ByAppIdUsersRequest
{
    public required string AppId { get; init; }

    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>email</c>, <c>id</c>, <c>name</c>, <c>status</c></description></item>
    ///   <item><description><b>date:</b> <c>lastLoginDtm</c>, <c>lastModifiedDtm</c></description></item>
    ///   <item><description><b>boolean:</b> <c>deleted</c></description></item>
    /// </list>
    /// <para>
    ///
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>status eq "Active"</c> — Accounts that are currently active</description></item>
    ///   <item><description><c>email co "@example.com"</c> — Accounts with an example.com email address</description></item>
    ///   <item><description><c>lastLoginDtm ge "2024-01-01"</c> — Accounts that logged in on or after 1 Jan 2024</description></item>
    ///   <item><description><c>not (lastLoginDtm pr)</c> — Accounts that have never logged in</description></item>
    ///   <item><description><c>deleted eq true</c> — Show deleted accounts (excluded by default)</description></item>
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
