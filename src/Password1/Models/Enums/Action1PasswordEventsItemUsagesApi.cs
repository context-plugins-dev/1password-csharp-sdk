using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

/// <summary>
/// The type of action performed on the item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Action1PasswordEventsItemUsagesApi>))]
public sealed class Action1PasswordEventsItemUsagesApi : OpenStringEnum<Action1PasswordEventsItemUsagesApi>
{
    private Action1PasswordEventsItemUsagesApi(string value) : base(value)
    {
    }

    public static readonly Action1PasswordEventsItemUsagesApi Fill = new("fill");

    public static readonly Action1PasswordEventsItemUsagesApi Copy = new("copy");

    public static readonly Action1PasswordEventsItemUsagesApi Reveal = new("reveal");

    public static readonly Action1PasswordEventsItemUsagesApi SsoFill = new("sso-fill");

    public static readonly Action1PasswordEventsItemUsagesApi SecureCopy = new("secure-copy");

    public TResult Match<TResult>(Func<TResult> onFill,
        Func<TResult> onCopy,
        Func<TResult> onReveal,
        Func<TResult> onSsoFill,
        Func<TResult> onSecureCopy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Fill => onFill(),
            _ when this == Copy => onCopy(),
            _ when this == Reveal => onReveal(),
            _ when this == SsoFill => onSsoFill(),
            _ when this == SecureCopy => onSecureCopy(),
            _ => otherwise(Value)
        };

    public void Match(Action onFill,
        Action onCopy,
        Action onReveal,
        Action onSsoFill,
        Action onSecureCopy,
        Action<string> otherwise)
    {
        if (this == Fill) onFill();
        else if (this == Copy) onCopy();
        else if (this == Reveal) onReveal();
        else if (this == SsoFill) onSsoFill();
        else if (this == SecureCopy) onSecureCopy();
        else otherwise(Value);
    }
}
