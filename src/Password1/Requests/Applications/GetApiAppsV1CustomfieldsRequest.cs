using System;
using Password1.Core.Validation.Attributes;

namespace Password1.Requests.Applications;

/// <summary>
/// The inputs of the GetApiAppsV1Customfields operation.
/// </summary>
public sealed record GetApiAppsV1CustomfieldsRequest
{
    /// <summary>
    /// A SCIM-style filter expression restricting the items returned. See the Filtering section of the introduction for the operators and syntax; the filterable fields are listed per resource.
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
