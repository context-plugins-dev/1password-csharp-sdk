using System.Text.Json.Serialization;
using Password1.Models.Enums;

namespace Password1.Models;

/// <summary>
/// An application a person has an account on
/// </summary>
public record PersonApp
{
    /// <summary>
    /// The application's unique ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The application name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The application's status in SaaS Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSaaSManagerApplicationsApi? Status { get; init; }

    /// <summary>
    /// The person's account on the application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appUser")]
    public AppAccount? AppUser { get; init; }
}
