using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;
using Password1.Core.Models;

namespace Password1.Models;

/// <summary>
/// An error response (RFC 7807 problem details).
/// </summary>
public record ErrorErrorSaaSManagerApplicationsApi
{
    /// <summary>
    /// A URI reference identifying the problem type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// A short, human-readable summary of the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The HTTP status code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; }

    /// <summary>
    /// A human-readable explanation specific to this occurrence of the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("detail")]
    public string? Detail { get; init; }

    /// <summary>
    /// Validation errors keyed by field name. Present on 400 responses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errors")]
    public IReadOnlyDictionary<string, JsonElement>? Errors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A trace identifier for correlating the error with SaaS Manager support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traceId")]
    public string? TraceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ErrorErrorSaaSManagerApplicationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Title.ValueEquals(other.Title)
            && Status.ValueEquals(other.Status)
            && Detail.ValueEquals(other.Detail)
            && Errors.ValueEquals(other.Errors)
            && TraceId.ValueEquals(other.TraceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Title);
        hash.AddValue(Status);
        hash.AddValue(Detail);
        hash.AddValue(Errors);
        hash.AddValue(TraceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
