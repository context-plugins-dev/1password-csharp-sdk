using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The result status of the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Result>))]
public sealed record Result : OpenStringEnum<Result>
{
    private Result(string value) : base(value)
    {
    }

    public static readonly Result Success = new("SUCCESS");

    public static readonly Result Deny = new("DENY");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onDeny, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
