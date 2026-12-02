using System;
using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// App license details
/// </summary>
public record License
{
    /// <summary>
    /// The name of the license
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The licence plan id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("licensePlanId")]
    public string? LicensePlanId { get; init; }

    /// <summary>
    /// The date the license started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The renewal date of the license
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("renewalDate")]
    public DateTimeOffset? RenewalDate { get; init; }

    /// <summary>
    /// The date the license was terminated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminatedDate")]
    public DateTimeOffset? TerminatedDate { get; init; }

    /// <summary>
    /// The timestamp that this data was last updated at
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDtm")]
    public DateTimeOffset? LastModifiedDtm { get; init; }
}
