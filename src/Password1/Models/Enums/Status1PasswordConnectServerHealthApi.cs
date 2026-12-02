using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The status of the dependency.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status1PasswordConnectServerHealthApi>))]
public sealed record Status1PasswordConnectServerHealthApi : OpenStringEnum<Status1PasswordConnectServerHealthApi>
{
    private Status1PasswordConnectServerHealthApi(string value) : base(value)
    {
    }

    public static readonly Status1PasswordConnectServerHealthApi Active = new("ACTIVE");

    public static readonly Status1PasswordConnectServerHealthApi Inactive = new("INACTIVE");

    public static readonly Status1PasswordConnectServerHealthApi Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onError, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
