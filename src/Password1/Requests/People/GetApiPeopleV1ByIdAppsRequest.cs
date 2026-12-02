using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.People;

/// <summary>
/// The inputs of the GetApiPeopleV1ByIdApps operation.
/// </summary>
public sealed record GetApiPeopleV1ByIdAppsRequest
{
    /// <summary>
    /// The person's SaaS Manager ID (UUID) or an email address.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>appUser.email</c>, <c>appUser.id</c>, <c>appUser.name</c>, <c>appUser.status</c>, <c>app[status]</c>, <c>id</c>, <c>name</c>, <c>status</c></description></item>
    ///   <item><description><b>date:</b> <c>appUser.lastLoginDtm</c>, <c>appUser.lastModifiedDtm</c></description></item>
    ///   <item><description><b>boolean:</b> <c>appUser.deleted</c></description></item>
    /// </list>
    /// <para>
    ///
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>name sw "Sales"</c> — Applications whose name starts with "Sales"</description></item>
    ///   <item><description><c>appUser.status eq "Active"</c> — Applications where the person's account is active</description></item>
    ///   <item><description><c>appUser.lastLoginDtm ge "2024-01-01"</c> — Applications the person logged in to on or after 1 Jan 2024</description></item>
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
