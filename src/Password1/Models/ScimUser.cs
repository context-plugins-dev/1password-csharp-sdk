using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Password1.Core.Extensions;

namespace Password1.Models;

public record ScimUser
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemas")]
    public IReadOnlyList<string>? Schemas { get; init; }

    /// <summary>
    /// Unique identifier for the user, typically their email address. Required; must belong to a domain verified for your organization. Immutable once set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userName")]
    public string? UserName { get; init; }

    /// <summary>
    /// The components of the user's name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public ScimName? Name { get; init; }

    /// <summary>
    /// The user's display name (derived from their name on output). Server-controlled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nickName")]
    public string? NickName { get; init; }

    /// <summary>
    /// Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileUrl")]
    public string? ProfileUrl { get; init; }

    /// <summary>
    /// The user's job title, e.g. "Vice President".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userType")]
    public string? UserType { get; init; }

    /// <summary>
    /// The user's preferred language; mirrors locale on output. Set locale instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredLanguage")]
    public string? PreferredLanguage { get; init; }

    /// <summary>
    /// The user's default locale, e.g. "en-US", used for localizing currency, dates and numbers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public string? Locale { get; init; }

    /// <summary>
    /// The user's time zone in IANA ("Olson") format, e.g. "America/Los_Angeles".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Whether the user is active. <c>false</c> suspends the user's SaaS Manager access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active")]
    public bool? Active { get; init; }

    /// <summary>
    /// A password for the user. Write-only; accepted for SCIM compatibility but never returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("password")]
    public string? Password { get; init; }

    /// <summary>
    /// Email addresses for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emails")]
    public IReadOnlyList<ScimEmail>? Emails { get; init; }

    /// <summary>
    /// Phone numbers for the user. Only the first value is stored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phoneNumbers")]
    public IReadOnlyList<ScimPhoneNumber>? PhoneNumbers { get; init; }

    /// <summary>
    /// Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("photos")]
    public IReadOnlyList<ScimPhoto>? Photos { get; init; }

    /// <summary>
    /// A physical mailing address. Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addresses")]
    public IReadOnlyList<ScimAddress>? Addresses { get; init; }

    /// <summary>
    /// Groups the user belongs to. Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<ScimRef>? Groups { get; init; }

    /// <summary>
    /// Entitlements held by the user. Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entitlements")]
    public IReadOnlyList<ScimEntitlement>? Entitlements { get; init; }

    /// <summary>
    /// The SaaS Manager roles assigned to the user. Each role's <c>value</c> must match an existing role name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<ScimRole>? Roles { get; init; }

    /// <summary>
    /// Accepted for SCIM compatibility but ignored (not stored or returned).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x509Certificates")]
    public IReadOnlyList<Scimx509Certificate>? X509Certificates { get; init; }

    /// <summary>
    /// The service-provider-assigned SCIM resource ID. Server-controlled; ignored on requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// An identifier for the resource as defined by the provisioning client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// Resource metadata (created/last-modified timestamps, resource type, location). Server-controlled; ignored on requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ScimUserMetadata? Meta { get; init; }

    public virtual bool Equals(ScimUser? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schemas.ValueEquals(other.Schemas)
            && UserName.ValueEquals(other.UserName)
            && Name.ValueEquals(other.Name)
            && DisplayName.ValueEquals(other.DisplayName)
            && NickName.ValueEquals(other.NickName)
            && ProfileUrl.ValueEquals(other.ProfileUrl)
            && Title.ValueEquals(other.Title)
            && UserType.ValueEquals(other.UserType)
            && PreferredLanguage.ValueEquals(other.PreferredLanguage)
            && Locale.ValueEquals(other.Locale)
            && Timezone.ValueEquals(other.Timezone)
            && Active.ValueEquals(other.Active)
            && Password.ValueEquals(other.Password)
            && Emails.ValueEquals(other.Emails)
            && PhoneNumbers.ValueEquals(other.PhoneNumbers)
            && Photos.ValueEquals(other.Photos)
            && Addresses.ValueEquals(other.Addresses)
            && Groups.ValueEquals(other.Groups)
            && Entitlements.ValueEquals(other.Entitlements)
            && Roles.ValueEquals(other.Roles)
            && X509Certificates.ValueEquals(other.X509Certificates)
            && Id.ValueEquals(other.Id)
            && ExternalId.ValueEquals(other.ExternalId)
            && Meta.ValueEquals(other.Meta);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schemas);
        hash.AddValue(UserName);
        hash.AddValue(Name);
        hash.AddValue(DisplayName);
        hash.AddValue(NickName);
        hash.AddValue(ProfileUrl);
        hash.AddValue(Title);
        hash.AddValue(UserType);
        hash.AddValue(PreferredLanguage);
        hash.AddValue(Locale);
        hash.AddValue(Timezone);
        hash.AddValue(Active);
        hash.AddValue(Password);
        hash.AddValue(Emails);
        hash.AddValue(PhoneNumbers);
        hash.AddValue(Photos);
        hash.AddValue(Addresses);
        hash.AddValue(Groups);
        hash.AddValue(Entitlements);
        hash.AddValue(Roles);
        hash.AddValue(X509Certificates);
        hash.AddValue(Id);
        hash.AddValue(ExternalId);
        hash.AddValue(Meta);

        return hash.ToHashCode();
    }
}
