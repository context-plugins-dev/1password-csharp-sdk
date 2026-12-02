using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The category of the sign-in attempt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category1PasswordEventsSignInAttemptsApi>))]
public sealed record Category1PasswordEventsSignInAttemptsApi : OpenStringEnum<Category1PasswordEventsSignInAttemptsApi>
{
    private Category1PasswordEventsSignInAttemptsApi(string value) : base(value)
    {
    }

    public static readonly Category1PasswordEventsSignInAttemptsApi Success = new("success");

    public static readonly Category1PasswordEventsSignInAttemptsApi CredentialsFailed = new("credentials_failed");

    public static readonly Category1PasswordEventsSignInAttemptsApi MfaFailed = new("mfa_failed");

    public static readonly Category1PasswordEventsSignInAttemptsApi ModernVersionRequired = new(
        "modern_version_required");

    public static readonly Category1PasswordEventsSignInAttemptsApi SsoFailed = new("sso_failed");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onCredentialsFailed,
        Func<TResult> onMfaFailed,
        Func<TResult> onModernVersionRequired,
        Func<TResult> onSsoFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == CredentialsFailed => onCredentialsFailed(),
            _ when this == MfaFailed => onMfaFailed(),
            _ when this == ModernVersionRequired => onModernVersionRequired(),
            _ when this == SsoFailed => onSsoFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess,
        Action onCredentialsFailed,
        Action onMfaFailed,
        Action onModernVersionRequired,
        Action onSsoFailed,
        Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == CredentialsFailed) onCredentialsFailed();
        else if (this == MfaFailed) onMfaFailed();
        else if (this == ModernVersionRequired) onModernVersionRequired();
        else if (this == SsoFailed) onSsoFailed();
        else otherwise(Value);
    }
}
