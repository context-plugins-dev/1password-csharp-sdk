using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Password1.Core.Models;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// The request body for creating a new partner billing account.
/// </summary>
public record CreateAccountRequest
{
    /// <summary>
    /// The unique identifier for the customer's billing account, supplied by the partner. Can be up to 200 characters with alphanumeric characters, hyphens, and periods.
    /// </summary>
    [JsonPropertyName("account_uid")]
    [MaxLength(200)]
    [RegularExpression("^[A-Za-z0-9.\\-]+$")]
    public required string AccountUid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The 1Password account type for the customer. Individual (I) or Family (F). Team and business accounts are not supported.
    /// </summary>
    [JsonPropertyName("account_type")]
    public required AccountTypeCreateAccountRequest AccountType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The domain the customer can use for their new or existing 1Password account.
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional date and time to remove the customer's account from the partner billing service. ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ends_at")]
    public DateTimeOffset? EndsAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
