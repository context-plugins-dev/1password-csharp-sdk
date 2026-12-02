using System;
using System.Text.Json.Serialization;
using Password1.Core.Enum;

namespace Password1.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PersonStatus>))]
public sealed record PersonStatus : OpenStringEnum<PersonStatus>
{
    private PersonStatus(string value) : base(value)
    {
    }

    public static readonly PersonStatus New = new("New");

    public static readonly PersonStatus Terminated = new("Terminated");

    public static readonly PersonStatus Active = new("Active");

    public static readonly PersonStatus Unknown = new("Unknown");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onTerminated,
        Func<TResult> onActive,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Terminated => onTerminated(),
            _ when this == Active => onActive(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onTerminated, Action onActive, Action onUnknown, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Terminated) onTerminated();
        else if (this == Active) onActive();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
