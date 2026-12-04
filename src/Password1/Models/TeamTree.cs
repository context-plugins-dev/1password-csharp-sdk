using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

/// <summary>
/// A team and its child teams, nested as a tree
/// </summary>
public record TeamTree
{
    /// <summary>
    /// The team's immediate child teams
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("children")]
    public IReadOnlyList<TeamTree>? Children { get; init; }

    /// <summary>
    /// The team's unique ID. Omit when creating a team by name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The team's name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    public virtual bool Equals(TeamTree? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Children.ValueEquals(other.Children)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Children);
        hash.AddValue(Id);
        hash.AddValue(Name);

        return hash.ToHashCode();
    }
}
