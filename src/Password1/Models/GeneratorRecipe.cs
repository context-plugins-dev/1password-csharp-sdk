using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Core.Models;
using Password1.Core.Validation.Attributes;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// Configuration for generating a random value for a field, such as password length and character types.
/// </summary>
public record GeneratorRecipe
{
    /// <summary>
    /// The length of the generated value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("length")]
    [Minimum(1)]
    [Maximum(64)]
    public int? Length { get; init; }

    /// <summary>
    /// The character sets to use when generating the value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("characterSets")]
    public IReadOnlyList<CharacterSet>? CharacterSets { get; init; }

    /// <summary>
    /// Characters to exclude from the generated value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeCharacters")]
    public string? ExcludeCharacters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GeneratorRecipe? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Length.ValueEquals(other.Length)
            && CharacterSets.ValueEquals(other.CharacterSets)
            && ExcludeCharacters.ValueEquals(other.ExcludeCharacters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Length);
        hash.AddValue(CharacterSets);
        hash.AddValue(ExcludeCharacters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
