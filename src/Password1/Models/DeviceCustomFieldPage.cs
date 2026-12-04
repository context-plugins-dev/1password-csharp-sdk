using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record DeviceCustomFieldPage
{
    /// <summary>
    /// The URL of the next page of results. Absent when there are no more results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next")]
    public string? Next { get; init; }

    /// <summary>
    /// The page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<DeviceField>? Results { get; init; }

    public virtual bool Equals(DeviceCustomFieldPage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Next.ValueEquals(other.Next)
            && Results.ValueEquals(other.Results);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Next);
        hash.AddValue(Results);

        return hash.ToHashCode();
    }
}
