using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Core.Models;
using Password1.Core.Validation.Attributes;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// The recipe is used in conjunction with the "generate" property to set the character set used to generate a new secure value
/// </summary>
public record GeneratorRecipe
{
    /// <summary>
    /// Length of the generated value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("length")]
    [Minimum(1)]
    [Maximum(64)]
    public int? Length { get; init; } = 32;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("characterSets")]
    [UniqueItems]
    public IReadOnlyList<CharacterSet>? CharacterSets { get; init; }

    /// <summary>
    /// List of all characters that should be excluded from generated passwords.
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
