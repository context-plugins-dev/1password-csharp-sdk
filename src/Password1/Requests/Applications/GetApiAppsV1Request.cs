using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Applications;

/// <summary>
/// The inputs of the GetApiAppsV1 operation.
/// </summary>
public sealed record GetApiAppsV1Request
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
    /// <para>
    /// <b>Filterable fields</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><b>string:</b> <c>createdBy.email</c>, <c>createdBy.name</c>, <c>createdBy.userId</c>, <c>description</c>, <c>id</c>, <c>instanceName</c>, <c>licenses[name]</c>, <c>logoUrl</c>, <c>mainCategory.id</c>, <c>mainCategory.name</c>, <c>name</c>, <c>otherCategories[id]</c>, <c>otherCategories[name]</c>, <c>riskLevel</c>, <c>signOnUrl</c>, <c>status</c>, <c>vendor.id</c>, <c>vendor.name</c></description></item>
    ///   <item><description><b>date:</b> <c>createdDtm</c>, <c>lastModifiedDtm</c>, <c>licenses[lastModifiedDtm]</c>, <c>licenses[renewalDate]</c>, <c>licenses[startDate]</c>, <c>licenses[terminatedDate]</c></description></item>
    ///   <item><description><b>boolean:</b> <c>deleted</c></description></item>
    ///   <item><description><b>custom fields:</b> <c>customFields.&lt;name&gt;</c></description></item>
    /// </list>
    /// <para>
    /// <b>Filter examples</b>
    /// </para>
    /// <list type="bullet">
    ///   <item><description><c>name eq "Zoom"</c> — The application named Zoom</description></item>
    ///   <item><description><c>name sw "Bam"</c> — Applications whose name starts with "Bam", e.g. BambooHR</description></item>
    ///   <item><description><c>vendor.name eq "Microsoft"</c> — Applications whose vendor is Microsoft</description></item>
    ///   <item><description><c>licenses[renewalDate ge "2022-01-01"]</c> — Applications with a license that renews on or after 1 Jan 2022</description></item>
    ///   <item><description><c>not (licenses[name] pr)</c> — Applications with no license plans</description></item>
    ///   <item><description><c>lastModifiedDtm ge "2021-06-01"</c> — Applications modified on or after 1 Jun 2021</description></item>
    ///   <item><description><c>deleted eq true</c> — Show deleted applications (excluded by default)</description></item>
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
