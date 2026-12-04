using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Core.Models;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// Represents a complete 1Password item including all fields, sections, and associated metadata. Used for creating and updating items.
/// </summary>
public record FullItem
{
    /// <summary>
    /// The unique identifier for the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    /// <summary>
    /// The title of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// A reference to a vault.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vault")]
    public VaultRef? Vault { get; init; }

    /// <summary>
    /// The category of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("category")]
    public Category? Category { get; init; }

    /// <summary>
    /// URLs associated with the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("urls")]
    public IReadOnlyList<Url>? Urls { get; init; }

    /// <summary>
    /// Whether the item is marked as a favorite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("favorite")]
    public bool? Favorite { get; init; }

    /// <summary>
    /// Tags applied to the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// The version number of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>
    /// The state of the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public State? State { get; init; }

    /// <summary>
    /// The date and time the item was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The date and time the item was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The UUID of the user who last edited the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastEditedBy")]
    public Guid? LastEditedBy { get; init; }

    /// <summary>
    /// The fields of the item containing secrets and metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyList<Field>? Fields { get; init; }

    /// <summary>
    /// Sections used to organize fields within the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sections")]
    public IReadOnlyList<Section>? Sections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FullItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && Vault.ValueEquals(other.Vault)
            && Category.ValueEquals(other.Category)
            && Urls.ValueEquals(other.Urls)
            && Favorite.ValueEquals(other.Favorite)
            && Tags.ValueEquals(other.Tags)
            && Version.ValueEquals(other.Version)
            && State.ValueEquals(other.State)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && LastEditedBy.ValueEquals(other.LastEditedBy)
            && Fields.ValueEquals(other.Fields)
            && Sections.ValueEquals(other.Sections)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(Vault);
        hash.AddValue(Category);
        hash.AddValue(Urls);
        hash.AddValue(Favorite);
        hash.AddValue(Tags);
        hash.AddValue(Version);
        hash.AddValue(State);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(LastEditedBy);
        hash.AddValue(Fields);
        hash.AddValue(Sections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
