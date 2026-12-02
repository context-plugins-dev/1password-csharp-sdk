using System.Text.Json.Serialization;

namespace Password1.Models;

/// <summary>
/// Links to pages containing application details
/// </summary>
public record AppLinks
{
    /// <summary>
    /// The application url, typically the sign on page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("application")]
    public string? Application { get; init; }

    /// <summary>
    /// Official application blog url
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blog")]
    public string? Blog { get; init; }

    /// <summary>
    /// The url of the application's documentation or help
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("help")]
    public string? Help { get; init; }

    /// <summary>
    /// The home page for the application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homePage")]
    public string? HomePage { get; init; }

    /// <summary>
    /// A page with application pricing details
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pricing")]
    public string? Pricing { get; init; }

    /// <summary>
    /// A page containing application's privacy policy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privacyPolicy")]
    public string? PrivacyPolicy { get; init; }

    /// <summary>
    /// A page containing security information for the application
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("security")]
    public string? Security { get; init; }

    /// <summary>
    /// The application's sign up page
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signUp")]
    public string? SignUp { get; init; }

    /// <summary>
    /// The application's terms and conditions page. Never read, much like this text
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("termsOfService")]
    public string? TermsOfService { get; init; }
}
