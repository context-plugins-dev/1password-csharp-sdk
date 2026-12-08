using System;
using System.Text.Json.Serialization;
using Password1.Core.Models;
using Password1.Models.Enums;

namespace Password1.Models;

public record Field
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("section")]
    public SectionField? Section { get; init; }

    [JsonPropertyName("type")]
    public Type1PasswordConnectItemsApi Type { get; init; } = Type1PasswordConnectItemsApi.String;

    /// <summary>
    /// Some item types, Login and Password, have fields used for autofill. This property indicates that purpose and is required for some item types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("purpose")]
    public Purpose? Purpose { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>
    /// If value is not present then a new value should be generated for this field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generate")]
    public bool? Generate { get; init; } = false;

    /// <summary>
    /// The recipe is used in conjunction with the "generate" property to set the character set used to generate a new secure value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recipe")]
    public GeneratorRecipe? Recipe { get; init; }

    /// <summary>
    /// For fields with a purpose of <c>PASSWORD</c> this is the entropy of the value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entropy")]
    public double? Entropy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
