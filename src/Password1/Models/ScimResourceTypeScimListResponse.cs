using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record ScimResourceTypeScimListResponse
{
    /// <summary>
    /// The total number of results matching the query, across all pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResults")]
    public int? TotalResults { get; init; }

    /// <summary>
    /// The number of results returned in this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("itemsPerPage")]
    public int? ItemsPerPage { get; init; }

    /// <summary>
    /// The 1-based index of the first result in this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startIndex")]
    public int? StartIndex { get; init; }

    /// <summary>
    /// The SCIM schema URIs for this response. Always the SCIM <c>ListResponse</c> schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemas")]
    public IReadOnlyList<string>? Schemas { get; init; }

    /// <summary>
    /// The resources returned in this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<ScimResourceType>? Resources { get; init; }

    public virtual bool Equals(ScimResourceTypeScimListResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalResults.ValueEquals(other.TotalResults)
            && ItemsPerPage.ValueEquals(other.ItemsPerPage)
            && StartIndex.ValueEquals(other.StartIndex)
            && Schemas.ValueEquals(other.Schemas)
            && Resources.ValueEquals(other.Resources);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalResults);
        hash.AddValue(ItemsPerPage);
        hash.AddValue(StartIndex);
        hash.AddValue(Schemas);
        hash.AddValue(Resources);

        return hash.ToHashCode();
    }
}
