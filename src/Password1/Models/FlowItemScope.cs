using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Password1.Models;

public record FlowItemScope
{
    /// <summary>
    /// The single person the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("person")]
    public FlowPerson? Person { get; init; }

    /// <summary>
    /// The set of people the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("people")]
    public IReadOnlyList<FlowPerson>? People { get; init; }

    /// <summary>
    /// The single application the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("app")]
    public FlowApp? App { get; init; }

    /// <summary>
    /// The set of applications the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apps")]
    public IReadOnlyList<FlowApp>? Apps { get; init; }

    /// <summary>
    /// The single application account the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appUser")]
    public FlowAppUser? AppUser { get; init; }

    /// <summary>
    /// The set of application accounts the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appUsers")]
    public IReadOnlyList<FlowAppUser>? AppUsers { get; init; }

    /// <summary>
    /// The task the run operates on, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("task")]
    public FlowTask? Task { get; init; }

    /// <summary>
    /// The requested workflow variable values, keyed by variable ID. Only returned for variables named in the "variables" query parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyDictionary<string, object>? Variables { get; init; }
}
