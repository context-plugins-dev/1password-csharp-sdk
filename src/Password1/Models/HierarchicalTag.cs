using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

/// <summary>
/// A hierarchical tag with its children
/// </summary>
public record HierarchicalTag
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("children")]
    public IReadOnlyList<HierarchicalTag>? Children { get; init; }

    /// <summary>
    /// The tag id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// International version of the tag
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameIntl")]
    public IReadOnlyDictionary<string, string>? NameIntl
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(HierarchicalTag? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Children.ValueEquals(other.Children)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && NameIntl.ValueEquals(other.NameIntl);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Children);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(NameIntl);

        return hash.ToHashCode();
    }
}
