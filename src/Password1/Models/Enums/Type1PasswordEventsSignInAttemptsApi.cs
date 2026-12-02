using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The type of sign-in method used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1PasswordEventsSignInAttemptsApi>))]
public sealed record Type1PasswordEventsSignInAttemptsApi : OpenStringEnum<Type1PasswordEventsSignInAttemptsApi>
{
    private Type1PasswordEventsSignInAttemptsApi(string value) : base(value)
    {
    }

    public static readonly Type1PasswordEventsSignInAttemptsApi CredentialsOk = new("credentials_ok");

    public static readonly Type1PasswordEventsSignInAttemptsApi MfaOk = new("mfa_ok");

    public static readonly Type1PasswordEventsSignInAttemptsApi PasswordSecretBad = new("password_secret_bad");

    public static readonly Type1PasswordEventsSignInAttemptsApi MfaMissing = new("mfa_missing");

    public static readonly Type1PasswordEventsSignInAttemptsApi TotpDisabled = new("totp_disabled");

    public static readonly Type1PasswordEventsSignInAttemptsApi TotpBad = new("totp_bad");

    public static readonly Type1PasswordEventsSignInAttemptsApi U2FFailed = new("u2f_failed");

    public static readonly Type1PasswordEventsSignInAttemptsApi DuoFailed = new("duo_failed");

    public static readonly Type1PasswordEventsSignInAttemptsApi DuoNativeFailed = new("duo_native_failed");

    public static readonly Type1PasswordEventsSignInAttemptsApi SsoFailed = new("sso_failed");

    public TResult Match<TResult>(Func<TResult> onCredentialsOk,
        Func<TResult> onMfaOk,
        Func<TResult> onPasswordSecretBad,
        Func<TResult> onMfaMissing,
        Func<TResult> onTotpDisabled,
        Func<TResult> onTotpBad,
        Func<TResult> onU2FFailed,
        Func<TResult> onDuoFailed,
        Func<TResult> onDuoNativeFailed,
        Func<TResult> onSsoFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CredentialsOk => onCredentialsOk(),
            _ when this == MfaOk => onMfaOk(),
            _ when this == PasswordSecretBad => onPasswordSecretBad(),
            _ when this == MfaMissing => onMfaMissing(),
            _ when this == TotpDisabled => onTotpDisabled(),
            _ when this == TotpBad => onTotpBad(),
            _ when this == U2FFailed => onU2FFailed(),
            _ when this == DuoFailed => onDuoFailed(),
            _ when this == DuoNativeFailed => onDuoNativeFailed(),
            _ when this == SsoFailed => onSsoFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCredentialsOk,
        Action onMfaOk,
        Action onPasswordSecretBad,
        Action onMfaMissing,
        Action onTotpDisabled,
        Action onTotpBad,
        Action onU2FFailed,
        Action onDuoFailed,
        Action onDuoNativeFailed,
        Action onSsoFailed,
        Action<string> otherwise)
    {
        if (this == CredentialsOk) onCredentialsOk();
        else if (this == MfaOk) onMfaOk();
        else if (this == PasswordSecretBad) onPasswordSecretBad();
        else if (this == MfaMissing) onMfaMissing();
        else if (this == TotpDisabled) onTotpDisabled();
        else if (this == TotpBad) onTotpBad();
        else if (this == U2FFailed) onU2FFailed();
        else if (this == DuoFailed) onDuoFailed();
        else if (this == DuoNativeFailed) onDuoNativeFailed();
        else if (this == SsoFailed) onSsoFailed();
        else otherwise(Value);
    }
}
