using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Password1.Core.Models;

namespace Password1.Models;

public record Vault1PasswordConnectItemsApi
{
    [JsonPropertyName("id")]
    [RegularExpression("^[\\da-z]{26}$")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
